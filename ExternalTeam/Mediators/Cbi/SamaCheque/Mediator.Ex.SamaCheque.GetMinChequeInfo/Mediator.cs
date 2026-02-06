using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.SamaCheque.GetMinChequeInfo.Models;
using Mediator.Ex.SamaCheque.GetMinChequeInfo.Shares;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.SamaCheque.GetMinChequeInfo.Models.SubModels;
using HeaderHelper = Mediator.Ex.SamaCheque.GetMinChequeInfo.Helpers.HeaderHelper;

namespace Mediator.Ex.SamaCheque.GetMinChequeInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                CalculateHeaderOutputRequest(dispatcherMessage);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.XmlContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = (await dispatcherMessage.EndPointResponse?.XmlDeserialize<Response>())?.Body?.GetMinimumChequeInfoByIdChequeResponse?.GetMinimumChequeInfoByIdChequeResult;

                if (response == null)
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.OperationFailedProblem);

                IResult result;
                if (response.IsValid)
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    result = SuccessResult.Create(message, response);
                }
                else
                {
                    var (message, errors) = await CalculateErrorListAsync(requestManager, response);
                    result = UnsuccessResult.Create(message, response, errors);
                }
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region PrivateMethods

        private void CalculateHeaderOutputRequest(DispatcherMessage dispatcherMessage)
        {
            var authorization = $"{MediatorConst.Basic} {Convert.ToBase64String($"{dispatcherMessage.ApiOptions[MediatorConst.Username]}:{dispatcherMessage.ApiOptions[MediatorConst.Password]}".ConvertToBytes())}";
            var requestHeaders = new Dictionary<string, string>
                {
                    { MediatorConst.SoapAction, MediatorConst.SoapActionValue },
                    { MediatorConst.Authorization ,authorization },
                };

            HeaderHelper.AddHeaders(dispatcherMessage, requestHeaders);
        }

        private async Task<(Message, List<ErrorItem>)> CalculateErrorListAsync(IRequestManager requestManager, GetMinimumChequeInfoByIdChequeResultResponse response)
        {
            var errors = response.ErrorList.Error;
            var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.OperationFailedProblem);

            if (errors == null || !errors.Any())
                return (message, null);

            else if (errors.Count == 1 && string.IsNullOrWhiteSpace(errors.FirstOrDefault().Field))
            {
                message = await requestManager.GetThirdPartyResultMessages(MediatorConst.SourceName, errors.FirstOrDefault().ErrorCode);
                return (message, null);
            }
            else
            {
                var errorList = new List<ErrorItem>();

                foreach (var item in errors)
                {
                    var errorMessage = await requestManager.GetThirdPartyResultMessages(MediatorConst.SourceName, item.ErrorCode);

                    errorList.Add(new ErrorItem
                    {
                        Code = errorMessage.RsCode,
                        Desc = errorMessage.FaMessage,
                        ParamName = string.IsNullOrWhiteSpace(item.Field) ? null : item.Field,
                        ParamPath = string.IsNullOrWhiteSpace(item.Field) ? null : item.Field
                    });
                }
                return (message, errorList);
            }

        }
        #endregion
    }
}

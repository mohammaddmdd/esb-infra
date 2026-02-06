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
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.SamaCheque.BlockedAccountsInfo.Models;
using Mediator.Ex.SamaCheque.BlockedAccountsInfo.Shared;
using Mediator.Ex.SamaCheque.BlockedAccountsInfo.Helpers;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.SamaCheque.BlockedAccountsInfo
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
                dispatcherMessage.ContentType = SamaChequeConst.XmlContentType;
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
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("ResponseIsEmpty", (int)RsCodeType.OperationFailedProblem);

                var response = (await dispatcherMessage.EndPointResponse?.XmlDeserialize<Response>())?.Body?.GetBlockedAccountsByIdChequeResponse?.GetBlockedAccountsByIdChequeResult;
                if (response == null)
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.OperationFailedProblem);

                Result result = null;
                if (response.IsValid.ToSafeBool())
                {
                    result = Result.Set(await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult), response);
                    dispatcherMessage.EndPointResponse = result.ToJson();
                }
                else
                {
                    Message message;
                    List<ErrorItem> errorItems = null;

                    if (response?.ErrorList?.Errors?.Count == 1 && string.IsNullOrWhiteSpace(response.ErrorList.Errors[0].Field))
                        message = await requestManager.GetThirdPartyResultMessages(SamaChequeConst.SourceName, response.ErrorList.Errors[0].ErrorCode);
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.OperationFailedProblem);
                        errorItems = await CalculateErrorListAsync(requestManager, response);
                    }

                    result = Result.Set(message, response, errorItems);
                    dispatcherMessage.EndPointResponse = result.ToJson();
                }

                dispatcherMessage.ContentType = SamaChequeConst.JsonContentType;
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
            var authorization = $"{SamaChequeConst.Basic} {Convert.ToBase64String($"{dispatcherMessage.ApiOptions[SamaChequeConst.Username]}:{dispatcherMessage.ApiOptions[SamaChequeConst.Password]}".ConvertToBytes())}";
            var requestHeaders = new Dictionary<string, string>
                {
                    { SamaChequeConst.SoapAction, SamaChequeConst.SoapActionValue },
                    { SamaChequeConst.Authorization ,authorization },
                    { SamaChequeConst.ContentType, SamaChequeConst.XmlContentType },
                };

            HeadersHelper.AddHeaders(dispatcherMessage, requestHeaders);
        }

        private async Task<List<ErrorItem>> CalculateErrorListAsync(IRequestManager requestManager, GetBlockedAccountsByIdChequeResult response)
        {
            List<ErrorItem> errorList = null;

            if (response.ErrorList?.Errors != null && response.ErrorList.Errors.Any())
            {
                var pathList = new List<string>
                {
                    "IdCheque",
                    "RequestInfo"
                };
                errorList = new List<ErrorItem>();

                foreach (var item in response.ErrorList.Errors)
                {
                    var errorMessage = await requestManager.GetThirdPartyResultMessages(SamaChequeConst.SourceName, item.ErrorCode);

                    errorList.Add(new ErrorItem
                    {
                        Code = errorMessage.RsCode,
                        Desc = errorMessage.FaMessage,
                        ParamName = item.Field,
                        ParamPath = pathList.FirstOrDefault(f => f.IndexOf(item.Field, StringComparison.OrdinalIgnoreCase) >= 0) ?? item.Field
                    });
                }
            }

            return errorList;
        }

        #endregion
    }
}

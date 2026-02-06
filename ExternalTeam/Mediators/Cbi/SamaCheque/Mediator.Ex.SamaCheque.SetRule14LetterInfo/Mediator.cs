using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.SamaCheque.SetRule14LetterInfo.Shared;
using Mediator.Ex.SamaCheque.SetRule14LetterInfo.Models;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.SamaCheque.SetRule14LetterInfo.Helpers;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.SamaCheque.SetRule14LetterInfo
{
    public class Mediator : IMediator
    {
        private const string SoapActionUrl = "http://tempuri.org/IChequeService/SetRule14LetterInfo";

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                var auth = $"{dispatcherMessage.ApiOptions[SetRuleConst.Username]}:{dispatcherMessage.ApiOptions[SetRuleConst.Password]}";
                HeadersHelper.AddHeaders(dispatcherMessage, auth, SoapActionUrl);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = SetRuleConst.XmlContentType;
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
                var responseModel = (await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>())?.Body?.SetRule14LetterInfoResponse;

                if (responseModel == null)
                    throw new MediatorException("ResponseNull", (int)RsCodeType.OperationFailedProblem);

                var response = responseModel?.SetRule14LetterInfoResult;
                Message message;
                List<ErrorItem> errorList = null;

                if (response.IsValid)
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                else
                {
                    var generateInvalidData = await GenerateInvalidData(requestManager, response, errorList);
                    message = generateInvalidData.message;
                    errorList = generateInvalidData.errorList;
                }

                dispatcherMessage.EndPointResponse = Result.Create(response, message, errorList).ToSafeJson();
                dispatcherMessage.ContentType = SetRuleConst.JsonContentType;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region Private Methods
        private async Task<(Message message, List<ErrorItem> errorList)> GenerateInvalidData(IRequestManager requestManager, SetRule14LetterInfoResult response, List<ErrorItem> errorList)
        {
            Message message;
            if (response?.ErrorList?.Errors.Count == 1 && string.IsNullOrWhiteSpace(response.ErrorList.Errors[0].Field))
                message = await requestManager.GetThirdPartyResultMessages(SetRuleConst.SourceName, response.ErrorList.Errors[0].ErrorCode);
            else
            {
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.OperationFailedProblem);
                errorList = await CalculateErrorListAsync(requestManager, response);
            }
            return (message, errorList);

        }

        private async Task<List<ErrorItem>> CalculateErrorListAsync(IRequestManager requestManager, SetRule14LetterInfoResult response)
        {
            List<ErrorItem> errorList = null;

            if (response.ErrorList != null && response.ErrorList.Errors.Any())
            {
                var pathList = new List<string>
                {
                    "letterInfo.IdCheque",
                    "letterInfo.LetterDate",
                    "letterInfo.LetterNumber",
                    "RequestInfo"
                };
                errorList = new List<ErrorItem>();

                foreach (var item in response.ErrorList.Errors)
                {
                    var errorMessage = await requestManager.GetThirdPartyResultMessages(SetRuleConst.SourceName, item.ErrorCode);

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

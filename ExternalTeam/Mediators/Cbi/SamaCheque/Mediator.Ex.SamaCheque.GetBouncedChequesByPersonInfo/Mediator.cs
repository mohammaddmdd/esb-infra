using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Shared;
using Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models;
using Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Helpers;
using Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models.ResultModels;
using Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models.ResponseModels;

namespace Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo
{
    public class Mediator : IMediator
    {
        private const string SoapActionUrl = "http://tempuri.org/IChequeService/GetBouncedChequesByPersonInfo";

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                var auth = $"{dispatcherMessage.ApiOptions[GetBouncedConsts.Username]}:{dispatcherMessage.ApiOptions[GetBouncedConsts.Password]}";
                var data = new Dictionary<string, string>
                {
                    {GetBouncedConsts.Authorization,$"Basic {Convert.ToBase64String(auth.ConvertToBytes())}"},
                    { GetBouncedConsts.SoapAction,SoapActionUrl}
                };
                HeadersHelper.AddHeaders(dispatcherMessage, data);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = GetBouncedConsts.XmlContentType;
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
                var response = (await dispatcherMessage.EndPointResponse?.XmlDeserialize<Response>())?.Body?.GetBouncedChequesByPersonInfoResponse?.GetBouncedChequesByPersonInfoResult;

                if (response == null)
                    throw new MediatorException("ResponseNull", (int)RsCodeType.OperationFailedProblem);

                Message message;
                List<ErrorItem> errorList = null;

                if (response.IsValid.ToSafeBool())
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                else
                {
                    var generateInvalidData = await GenerateInvalidData(requestManager, response, errorList);
                    message = generateInvalidData.message;
                    errorList = generateInvalidData.errorList;
                }
                dispatcherMessage.ContentType = GetBouncedConsts.JsonContentType;
                dispatcherMessage.EndPointResponse = Result.Create(response, message, errorList).ToSafeJson();
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
        #region Private Methods
        private async Task<(Message message, List<ErrorItem> errorList)> GenerateInvalidData(IRequestManager requestManager, GetBouncedChequesByPersonInfoResult response, List<ErrorItem> errorList)
        {
            Message message;
            if (response?.ErrorList?.Errors.Count == 1 && string.IsNullOrWhiteSpace(response.ErrorList.Errors[0].Field))
                message = await requestManager.GetThirdPartyResultMessages(GetBouncedConsts.SourceName, response.ErrorList.Errors[0].ErrorCode);
            else
            {
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.OperationFailedProblem);
                errorList = await CalculateErrorListAsync(requestManager, response);
            }
            return (message, errorList);

        }

        private async Task<List<ErrorItem>> CalculateErrorListAsync(IRequestManager requestManager, GetBouncedChequesByPersonInfoResult response)
        {
            List<ErrorItem> errorList = null;

            if (response.ErrorList != null && response.ErrorList.Errors.Any())
            {
                var pathList = new List<string>
                {
                   $"{GetBouncedConsts.PersonInfoPropertyName}.{GetBouncedConsts.NationalIdPropertyName}" ,
                   $"{GetBouncedConsts.PersonInfoPropertyName}.{GetBouncedConsts.PersonTypePropertyName}" ,
                    GetBouncedConsts.RequestInfoPropertyName,
                };
                errorList = new List<ErrorItem>();
                foreach (var item in response.ErrorList?.Errors)
                {
                    var errorMessage = await requestManager.GetThirdPartyResultMessages(GetBouncedConsts.SourceName, item.ErrorCode);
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

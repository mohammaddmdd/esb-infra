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
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.SamaCheque.GetClearedChequesByPersonInfo.Models;
using HeaderHelper = Mediator.Ex.SamaCheque.GetClearedChequesByPersonInfo.Helpers.HeaderHelper;

namespace Mediator.Ex.SamaCheque.GetClearedChequesByPersonInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var outputRequest = OutputRequest.Create(inputRequest);

                var auth = $"{dispatcherMessage.ApiOptions["SamachequeUserName"]}:{dispatcherMessage.ApiOptions["SamachequePassword"]}";

                var data = new Dictionary<string, string>
                {
                    { "Authorization", $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" },
                    { "SOAPAction", $"http://tempuri.org/IChequeService/GetClearedChequesByPersonInfo" }
                };
                HeaderHelper.AddHeaders(dispatcherMessage, data);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException me)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = (await dispatcherMessage.EndPointResponse?.XmlDeserialize<Response>())?.Body?.GetClearedChequesByPersonInfoResponse?.GetClearedChequesByPersonInfoResult;

                if (response == null)
                    throw new MediatorException("ResponseNull", 1651);

                if (response.IsValid.ToSafeBool())
                    dispatcherMessage.EndPointResponse = Result.Set(response, await requestManager.GetResultMessageByRsCode(1)).ToJson();
                else
                {
                    Message message;
                    List<ErrorItem> errorItems = null;

                    if (response?.ErrorList?.Errors?.Count == 1 && string.IsNullOrWhiteSpace(response.ErrorList.Errors[0].Field))
                        message = await requestManager.GetThirdPartyResultMessages("SamaCheque", response.ErrorList.Errors[0].ErrorCode);
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode(1651);
                        errorItems = await CalculateErrorListAsync(requestManager, response);
                    }

                    dispatcherMessage.EndPointResponse = Result.Set(response, message, errorItems).ToJson();
                }

                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.ResponseHeaders = null;
            }
            catch (MediatorException me)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethod

        private async Task<List<ErrorItem>> CalculateErrorListAsync(IRequestManager requestManager, GetClearedChequesByPersonInfoResult response)
        {
            List<ErrorItem> errorList = null;

            if (response.ErrorList?.Errors != null && response.ErrorList.Errors.Any())
            {
                var pathList = new List<string>
                {
                    "PersonInfo.NationalId",
                    "PersonInfo.PersonType",
                    "RequestInfo"
                };
                errorList = new List<ErrorItem>();

                foreach (var item in response.ErrorList.Errors)
                {
                    var errorMessage = await requestManager.GetThirdPartyResultMessages("SamaCheque", item.ErrorCode);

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

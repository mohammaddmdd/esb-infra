using Microsoft.Extensions.Logging;
using Mediator.Ex.Rate.GetRates.Models;
using Mediator.Ex.Rate.GetRates.Shared;
using Mediator.Ex.Rate.GetRates.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Rate.GetRates
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();

                var username = CommonHelper.GetConfig(dispatcherMessage, GetRatesConst.UsernameKey);
                var password = CommonHelper.GetConfig(dispatcherMessage, GetRatesConst.PasswordKey);
                var outputRequest = OutputRequest.Set(inputRequest, username, password);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = GetRatesConst.ApplicationSoap;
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
                    throw new MediatorException("ResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = ((await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>())?.Body?.getRatesResponse?.@return) ?? throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;
                if (response.OK.GetValueOrDefault(false))
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    result = Result.CreateSuccess(message, response);
                }
                else
                {
                    var mappedMessage = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(GetRatesConst.RateResourceName, response.error);
                    var arzRateErrors = dispatcherMessage.ApiOptions[GetRatesConst.ArzRateErrors].SplitString(",").ToList();
                    var (message, errorList) = await GenerateError(requestManager, response, mappedMessage, arzRateErrors);
                    result = Result.CreateUnsuccess(message, errorList);
                }
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = GetRatesConst.ApplicationJson;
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


        #region Private methods
        private static async Task<(Message, List<ErrorItem>)> GenerateError(IRequestManager requestManager, @return response, Message mappedMessage, List<string> arzRateErrors)
        {
            if (arzRateErrors != null && arzRateErrors.Any() && arzRateErrors.Any(x => string.Equals(x, response.error, StringComparison.OrdinalIgnoreCase)))
            {
                string paramName = null;
                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.WrongInputParameters);
                if (response.error.Contains(GetRatesConst.Date, StringComparison.OrdinalIgnoreCase))
                {
                    if (response.error.Contains(GetRatesConst.PersianDate, StringComparison.OrdinalIgnoreCase))
                        paramName = nameof(InputRequest.PersianDate);
                    else
                        paramName = nameof(InputRequest.Date);
                }
                var errorList = new List<ErrorItem>()
                   {
                       new ErrorItem
                       {
                           Code = mappedMessage.RsCode,
                           Desc = mappedMessage.FaMessage,
                           ParamName = paramName,
                           ParamPath = paramName
                       }
                   };
                return (message, errorList);
            }
            else
                return (mappedMessage, null);
        }
        #endregion
    }
}

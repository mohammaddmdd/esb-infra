using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Rate.GetRatesWithCbiCode.Models;
using Mediator.Ex.Rate.GetRatesWithCbiCode.Shared;
using Mediator.Ex.Rate.GetRatesWithCbiCode.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Rate.GetRatesWithCbiCode
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();
                var username = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UsernameKey);
                var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PasswordKey);
                var outputRequest = OutputRequest.Set(inputRequest, username, password);
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.ApplicationText;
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
                var response =(await dispatcherMessage.EndPointResponse?.XmlDeserialize<Envelope>())?.Body?.getRatesWithCbiCodeResponse?.@return;
                if (response is null)
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;

                if (response.OK)
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    result = Result.CreateSuccess(message, response);
                }
                else
                {
                    var (message, errorList) = await GenerateError(dispatcherMessage, requestManager, response);
                    result = Result.CreateUnsuccess(message, response, errorList);
                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.ApplicationJson;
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

        private async Task<(Message, List<ErrorItem>)> GenerateError(DispatcherMessage dispatcherMessage, IRequestManager requestManager, @return response)
        {
            var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);

            var mappedMessage = await requestManager.GetThirdPartyResultMessages(MediatorConst.RateResourceName, response.error);
            var arzRateErrors = dispatcherMessage.ApiOptions[MediatorConst.ArzRateErrors].SplitString(",").ToList();
            if (arzRateErrors != null && arzRateErrors.Any() && arzRateErrors.Any(x => string.Equals(x, response.error, StringComparison.OrdinalIgnoreCase)))
            {
                string paramName = null;
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.WrongInputParameters);
                if (response.error.Contains(MediatorConst.Date, StringComparison.OrdinalIgnoreCase))
                {
                    if (response.error.Contains(MediatorConst.PersianDate, StringComparison.OrdinalIgnoreCase))
                        paramName = nameof(InputRequest.PersianDate);
                    else
                        paramName = nameof(InputRequest.Date);
                }
                else if (string.Equals(response.error, MediatorConst.RateNotExist, StringComparison.OrdinalIgnoreCase))
                    paramName = nameof(InputRequest.PayType);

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

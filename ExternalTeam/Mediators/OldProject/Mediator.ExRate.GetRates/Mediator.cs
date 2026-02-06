using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Rate.GetRatesOld.Models;
using Mediator.Ex.Rate.GetRatesOld.Shared;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Rate.GetRatesOld
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();
                var username = dispatcherMessage.ApiOptions[GetRatesConst.UsernameKey];
                var password = dispatcherMessage.ApiOptions[GetRatesConst.PasswordKey];
                var outputRequest = OutputRequest.Set(inputRequest, username, password);
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = GetRatesConst.ApplicationJson;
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
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;
                if (response.IsOK)
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    result = Result.Set(message, response, null);
                }
                else
                {
                    var (message, errorList) = await GenerateError(dispatcherMessage, requestManager, response);
                    result = Result.Set(message, response, errorList);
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
        private async Task<(Message, List<ErrorItem>)> GenerateError(DispatcherMessage dispatcherMessage, IRequestManager requestManager, Response response)
        {
            var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);

            if (response == null || response.IsOK)
                return (message, null);

            var mappedMessage = await requestManager.GetThirdPartyResultMessages(GetRatesConst.RateResourceName, response.Error);
            var arzRateErrors = dispatcherMessage.ApiOptions[GetRatesConst.ArzRateErrors].SplitString(",").ToList();
            if (arzRateErrors != null && arzRateErrors.Any() && arzRateErrors.Any(x => string.Equals(x, response.Error, StringComparison.OrdinalIgnoreCase)))
            {
                string paramName = null;
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.WrongInputParameters);
                if (response.Error.Contains(GetRatesConst.Date, StringComparison.OrdinalIgnoreCase))
                {
                    if (response.Error.Contains(GetRatesConst.PersianDate, StringComparison.OrdinalIgnoreCase))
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

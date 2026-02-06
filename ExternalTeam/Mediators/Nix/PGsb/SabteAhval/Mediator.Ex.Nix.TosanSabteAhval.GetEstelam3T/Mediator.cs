using Mediator.Ex.Nix.TosanSabteAhval.GetEstelam3T.Helpers;
using Mediator.Ex.Nix.TosanSabteAhval.GetEstelam3T.Shared;
using Mediator.Ex.Nix.TosanSabteAhval.GetEstelam3T.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using System.Linq;
using System;


//ESBEX-3235
namespace Mediator.Ex.Nix.TosanSabteAhval.GetEstelam3T
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var apiUsername = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UserName);
                var apiPassword = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Password);
                var keyhanUserId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.KeyhanUserId);
                var keyhanSerialKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.KeyhanSerialId);

                string outputRequest = OutputRequest.Create(apiUsername, apiPassword, keyhanUserId, keyhanSerialKey, inputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.XmlContentType;

                if (!dispatcherMessage.RequestHeaders.Any(q => q.Key.Equals(MediatorConst.Authorization, StringComparison.OrdinalIgnoreCase)))
                {
                    var authUsername = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.GsbUsername);
                    var authPassword = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.GsbPassword);
                    var auth = $"{authUsername}:{authPassword}";
                    var authHeader = $"{MediatorConst.Basic} " + Convert.ToBase64String(auth.ConvertToBytes());
                    dispatcherMessage.RequestHeaders.Add(MediatorConst.Authorization, new[] { authHeader });
                }

                CalculateHeaders(dispatcherMessage);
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
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();

                Message message;
                bool isSucceed;
                if (response.Body.getEstelam3TResponse.@return.estelam3TPersonInfoResult == null)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.RecordNotFoundGeneral);
                    isSucceed = true;
                }
                else if (string.IsNullOrWhiteSpace(response.Body.getEstelam3TResponse.@return.estelam3TPersonInfoResult.message))
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    isSucceed = true;
                }
                else if (response.Body.getEstelam3TResponse.@return.estelam3TPersonInfoResult.message.ToUpper() == "IS.EXCEPTED")
                {
                    await SetEndpointResponseWithSuccessWithException(response, requestManager, dispatcherMessage);
                    return;
                }
                else
                {
                    message = await requestManager.GetThirdPartyResultMessages(MediatorConst.SourceName, response.Body.getEstelam3TResponse.@return.estelam3TPersonInfoResult.message);
                    isSucceed = false;
                }

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.EndPointResponse = ResultModel.Set(message, response, isSucceed).ToJson();
            }
            catch (Exception ex)
            {
                throw new MediatorException(ex.Message, 0);
            }
        }


        #region Private Methods

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage)
        {
            var headersKeyValues = new Dictionary<string, string>
            {
                { MediatorConst.SoapAction, MediatorConst.SoapActionUrl},
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        private static async Task SetEndpointResponseWithSuccessWithException(Envelope response, IRequestManager requestManager, DispatcherMessage dispatcherMessage)
        {
            var exceptionObject = response?.Body?.getEstelam3TResponse?.@return?.estelam3TPersonInfoResult.exceptionMessage?.JsonDeserialize<ExceptionMessage>();
            var innerObject = exceptionObject?.Exceptions as JObject;
            var objectProperty = innerObject?.Properties().FirstOrDefault();
            var message = await requestManager.GetResultMessageByRsCode(MapExceptionTypeToEsb(objectProperty?.Name));
            dispatcherMessage.EndPointResponse = ResultModel
                .SetWithException(message, response, exceptionObject?.Exceptions ?? string.Empty)
                .ToJson();
        }

        private static int MapExceptionTypeToEsb(string exceptionType)
        {
            return exceptionType.ToLower() switch
            {
                "martyr" => 2313,
                "suspended" or "marked" => 2312,
                "cancellation" => 1676,
                "issue" => 2314,
                _ => 1,
            };
        }

        #endregion

    }
}

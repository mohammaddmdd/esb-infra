using System;
using System.Linq;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Barat.Finalize.Order.Shares;
using Mediator.Ex.Barat.Finalize.Order.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Barat.Finalize.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var ssoResponse = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.SsoMediatorName}");
                logger.LogInformation($"SsoResponse Is : {ssoResponse}");

                var ssoInputRequest = ssoResponse?.JsonDeserialize<SsoInputRequest>() ?? throw new MediatorException("SsoBankSignExtraIsNull", 0);

                logger.LogInformation($"SsoInputRequest Is : {ssoInputRequest.ToSafeJson()}");

                if (!ssoInputRequest.IsSuccess) 
                    new MediatorException("SsoBankSignExtraUnsuccess", 0);
                if (ssoInputRequest.ResultData is null || string.IsNullOrWhiteSpace(ssoInputRequest.ResultData.SignedData)) 
                    new MediatorException("SsoBankSignExtraResultDataNullOrSignedDataNull", 0);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
               
                var outputRequest = OutputRequest.Create(inputRequest, ssoInputRequest.ResultData?.SignedData);
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();

                dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.BaratMediatorName}", outputRequest.ToSafeJson());
                dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.BaratFinalizeEndorsementMediatorName}", outputRequest.ToSafeJson());
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }


        #region Private Method

        private static bool CanRemoveByPattern(DispatcherMessage dispatcherMessage)
        {
            var apiKeys = dispatcherMessage.StaticValues.TryGetValue("ValidApiKeys", out var validApiKeys);
            return !apiKeys || string.IsNullOrWhiteSpace(validApiKeys) || !validApiKeys.SplitString(",").Any(x => x == dispatcherMessage.ApiKey);
        }

        public static string RemoveByPattern(string response, string pattern)
        {
            var jObject = JObject.Parse(response);

            var patterns = pattern.SplitString(",");
            foreach (var item in patterns)
            {
                var token = jObject.SelectToken(item);
                token?.Parent.Remove();
            }

            return jObject.ToString();
        }

        #endregion
    }
}
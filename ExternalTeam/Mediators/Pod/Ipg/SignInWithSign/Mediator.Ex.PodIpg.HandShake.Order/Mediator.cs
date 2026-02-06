using Mediator.Ex.PodIpg.HandShake.Order.Models;
using Mediator.Ex.PodIpg.HandShake.Order.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.Ex.PodIpg.HandShake.Order
{
    public class Mediator : ISingleFlowMediator
    {
        /// <summary>
        /// در صورتی که KeyId در ورودی دریافت شده باشد مستقیما به سرویس SignInWithSign منتقل شده و عملیات امضا دیجیتال صورت میگیرد . در غیر این صورت برای در یافت 
        /// KeyId با ارسال DeviceUid به سرویس هندشیک (از کافیگ ) مقدار KeyId را دریافت کرده و امضا دیجیتال را انجام میدهیم
        /// </summary>
        /// <param name="dispatcherMessage"></param>
        /// <param name="logger"></param>
        /// <param name="requestManager"></param>
        /// <param name="cacheService"></param>
        /// <returns></returns>
        /// <exception cref="MediatorException"></exception>
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
  
                if (string.IsNullOrWhiteSpace(inputRequest.KeyId))
                {
                    dispatcherMessage.ApiOptions.TryGetValue(Settings.PodTokenModule, out string podTokenModule);
                    var ClientId = dispatcherMessage.ApiOptions[GetClientConfig(podTokenModule)];

                    var outputRequest = OutputRequest.Create(inputRequest, $"{dispatcherMessage.ApiOptions[Settings.DeviceUid].ToSafeString()}{DateTime.Now.Ticks.ToSafeString()}", ClientId);
                    dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixRequest}-{ConstVariables.HandShakeMediatorName}", outputRequest.ToSafeJson());
                }
                else
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.SignInWithSignMediatorName);

                dispatcherMessage.IsPreMediationStep = true;
                
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
       
        private string GetClientConfig(string podTokenModule)
        {
            Enum.TryParse(typeof(PodTokenModule), podTokenModule, true, out object module);
            string clientKey = string.Empty;
            switch (module)
            {
                case PodTokenModule.PodIpg:
                    clientKey = Settings.IpgClientId;
                    break;

                case PodTokenModule.PodDgt:
                    clientKey = Settings.DgtClientId;
                    break;

                default:
                    clientKey = Settings.DgtClientId;
                    break;
            }
            return clientKey;
        }
    }
}
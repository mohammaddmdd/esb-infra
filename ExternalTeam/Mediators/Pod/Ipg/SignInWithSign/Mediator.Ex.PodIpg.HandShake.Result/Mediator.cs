using Mediator.Ex.PodIpg.HandShake.Result.Models;
using Mediator.Ex.PodIpg.HandShake.Result.Models.ResultHandShakeModels;
using Mediator.Ex.PodIpg.HandShake.Result.Shared;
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

namespace Mediator.Ex.PodIpg.HandShake.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                string keyId = null;
                var result = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.HandShakeMediatorName}");
                var resultHandShake = result.JsonDeserialize<ResultHandShake>();

                if (resultHandShake.IsSuccess)
                {
                    keyId = resultHandShake.ResultData.KeyId;

                    var outputRequest = OutputRequest.Create(inputRequest, keyId);

                    dispatcherMessage.IsPreMediationStep = true;
                    dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixRequest}-{ConstVariables.SignInWithSignMediatorName}", outputRequest.ToSafeJson());
                }
                else
                    dispatcherMessage.EndPointResponse = resultHandShake.ToSafeJson();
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
    }
}
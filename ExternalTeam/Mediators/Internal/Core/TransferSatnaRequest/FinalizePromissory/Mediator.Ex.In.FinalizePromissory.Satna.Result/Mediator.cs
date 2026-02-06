using Mediator.Ex.In.FinalizePromissory.Satna.Result.Models;
using Mediator.Ex.In.FinalizePromissory.Satna.Result.Models.SubModels;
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

namespace Mediator.Ex.In.FinalizePromissory.Satna.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var satnaResult = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.TRANSFERSATNAREQUEST").JsonDeserialize<SatnaResult>();
                if (!satnaResult.IsSuccess)
                    dispatcherMessage.EndPointResponse = Models.Result.Set(satnaResult).ToJson();
                else
                {
                    var body = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");
                    if (string.IsNullOrEmpty(body))
                        body = dispatcherMessage.BodyBytes.ConvertToString();

                    var inputRequest = body.JsonDeserialize<InputRequest>();
                    var outputRequest = OutputRequest.Set(inputRequest, satnaResult);
                    dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.SAFTEH.FINALIZEPUBLISHREQUESTPROMISSORY", outputRequest.ToJson());
                    dispatcherMessage.IsPreMediationStep = true;
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
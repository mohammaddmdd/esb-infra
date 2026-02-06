using Mediator.Dgt.Pod.SSO.AddThings.Result.Models.ResultModels.AddThingsResultModels;
using Mediator.Dgt.Pod.SSO.AddThings.Result.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using AddUserResult = Mediator.Dgt.Pod.SSO.AddThings.Result.Models.Result;

namespace Mediator.Dgt.Pod.SSO.AddThings.Result
{
    /// <summary>
    /// ESBDGT-484, ESBDGT-480
    /// </summary>
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - SingleFlow");

                var addThingsExtraValue = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.AddThingsMediator.ToUpper()}").JsonDeserialize<AddThingsResult>();
                if (addThingsExtraValue.IsSuccess)
                {
                    logger.LogInformation($"AddThingsResultIsSuccess-FlowChangedTo: {ConstVariables.EditUserOrderMediator}");
                    dispatcherMessage.IsPreMediationStep = true;
                }
                else
                {
                    var ssoId = dispatcherMessage.GetExtraValue<string>(ConstVariables.UsersIdentitySsoId);
                    dispatcherMessage.EndPointResponse = AddUserResult.Create(addThingsExtraValue, ssoId).ToSafeJson();
                    logger.LogInformation($"AddThingsResultIsNotSuccess-EsbResultCreatedInMediator: {ConstVariables.AddThingsResultMediator}");
                }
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
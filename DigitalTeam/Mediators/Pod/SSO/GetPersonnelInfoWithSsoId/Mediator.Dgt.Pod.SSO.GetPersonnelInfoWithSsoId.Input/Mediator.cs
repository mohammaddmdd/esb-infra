using Mediator.Dgt.Pod.SSO.GetPersonnelInfoWithSsoId.Input.Models.GetPersonnelInfoWithSsoIdModels;
using Mediator.Dgt.Pod.SSO.GetPersonnelInfoWithSsoId.Input.Models.UsersIdentityModels;
using Mediator.Dgt.Pod.SSO.GetPersonnelInfoWithSsoId.Input.Shared;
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

namespace Mediator.Dgt.Pod.SSO.GetPersonnelInfoWithSsoId.Input
{
    /// <summary>
    /// ESBDGT-661 
    /// دریافت اطلاعات کارمندان بانک با استفاده از SSOID پادی
    /// </summary>
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<GetPersonnelInfoWithSsoIdInput>();

                var usersIdentityInput = UsersIdentityInput.Create(ConstVariables.IdIdentityType, inputRequest.SsoId);
                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixRequest}-{ConstVariables.UsersIdentityMediator.ToUpper()}", usersIdentityInput.ToSafeJson());

                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch($"Unhandled - {ex.Message}", ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
    }
}
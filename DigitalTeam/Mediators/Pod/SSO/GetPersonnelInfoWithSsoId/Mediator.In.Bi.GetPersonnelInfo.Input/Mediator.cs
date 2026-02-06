using Mediator.In.Bi.GetPersonnelInfo.Input.Models.GetPersonnelInfoModels;
using Mediator.In.Bi.GetPersonnelInfo.Input.Models.GetPersonnelInfoWithSsoIdModels;
using Mediator.In.Bi.GetPersonnelInfo.Input.Models.UsersIdentityModels;
using Mediator.In.Bi.GetPersonnelInfo.Input.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.In.Bi.GetPersonnelInfo.Input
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
                var usersIdentityResult = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.UsersIdentityMediator.ToUpper()}").JsonDeserialize<UsersIdentityResult>();
                if (usersIdentityResult.IsSuccess)
                {
                    var getPersonnelInfoInput = GetPersonnelInfoInput.Create(usersIdentityResult.ResultData);
                    dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixRequest}-{ConstVariables.GetPersonnelInfoMediator.ToUpper()}", getPersonnelInfoInput.ToSafeJson());
                    dispatcherMessage.IsPreMediationStep = true;
                }
                else
                {
                    dispatcherMessage.EndPointResponse = GetPersonnelInfoWithSsoIdResult.Create(usersIdentityResult).ToSafeJson();
                    dispatcherMessage.FlowState = false;
                }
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
using Mediator.Dgt.Pod.SSO.EditUser.Result.Models.ResultEditUserModels;
using Mediator.Dgt.Pod.SSO.EditUser.Result.Models.ResultUsersIdentityModels;
using Mediator.Dgt.Pod.SSO.EditUser.Result.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using AddUserResult = Mediator.Dgt.Pod.SSO.EditUser.Result.Models.Result;

namespace Mediator.Dgt.Pod.SSO.EditUser.Result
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

                var editUserExtraValue = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.EditUserMediator.ToUpper()}").JsonDeserialize<EditUserResult>();

                var usersIdentityExtraValue = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.UsersIdentityMediator.ToUpper()}");
                var usersIdentityResult = usersIdentityExtraValue.JsonDeserialize<UsersIdentityResult>();
                dispatcherMessage.EndPointResponse = AddUserResult.Create(editUserExtraValue, usersIdentityResult).ToSafeJson();

                logger.LogInformation($"EsbResultCreatedInMediator: {ConstVariables.EditUserResultMediator}");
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
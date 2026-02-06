using Mediator.Dgt.Pod.SSO.EditUser.Order.Models;
using Mediator.Dgt.Pod.SSO.EditUser.Order.Models.ResultModels.AddThingsResultModels;
using Mediator.Dgt.Pod.SSO.EditUser.Order.Shared;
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

namespace Mediator.Dgt.Pod.SSO.EditUser.Order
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

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var addThingsResult = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.AddThingsMediator.ToUpper()}")?.JsonDeserialize<AddThingsResult>();

                var editUserInputRequest = EditUserInputRequest.Create(addThingsResult?.ResultData?.PersonId, ConstVariables.IdIdentityType, inputRequest.NationalCode);

                dispatcherMessage.SetExtraValue($"{ConstVariables.IsNationalCodeTrust}", true);
                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixRequest}-{ConstVariables.EditUserMediator.ToUpper()}", editUserInputRequest.ToSafeJson());
                logger.LogInformation($"EditUserInputRequestCreated-FlowChangedTo: {ConstVariables.EditUserMediator}, ByNationalCode {inputRequest.NationalCode} ByPhoneNumber {inputRequest.PhoneNumber}");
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
    }
}
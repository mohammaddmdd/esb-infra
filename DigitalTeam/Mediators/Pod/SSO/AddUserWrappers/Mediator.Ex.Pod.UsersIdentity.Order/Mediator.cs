using Mediator.Ex.Pod.UsersIdentity.Order.Models;
using Mediator.Ex.Pod.UsersIdentity.Order.Shared;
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

namespace Mediator.Ex.Pod.UsersIdentity.Order
{
    /// <summary>
    /// ESBDGT-480, ESBDGT-482
    /// تعریف کاربر جدید
    /// </summary>
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - SingleFlow");

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                UsersIdentityInputRequest usersIdentityInputRequest = null;

                var usersIdentityState = dispatcherMessage.GetExtraValue<UsersIdentityState>($"{ConstVariables.UsersIdentityState}");
                switch (usersIdentityState)
                {
                    case UsersIdentityState.NationalCode:
                        {
                            usersIdentityInputRequest = UsersIdentityInputRequest.Create(ConstVariables.NationalCodeIdentityType, inputRequest.NationalCode);
                            logger.LogInformation($"UsersIdentityByNationalCode, ByNationalCode {inputRequest.NationalCode} ByPhoneNumber {inputRequest.PhoneNumber}");
                            break;
                        }
                    case UsersIdentityState.PhoneNumber:
                        {
                            usersIdentityInputRequest = UsersIdentityInputRequest.Create(ConstVariables.PhoneNumberIdentityType, inputRequest.PhoneNumber);
                            logger.LogInformation($"UsersIdentityByPhoneNumber, ByNationalCode {inputRequest.NationalCode} ByPhoneNumber {inputRequest.PhoneNumber}");
                            break;
                        }
                    default:
                        usersIdentityInputRequest = UsersIdentityInputRequest.Create(ConstVariables.NationalCodeIdentityType, inputRequest.NationalCode);
                        logger.LogInformation($"UsersIdentityNotHasDataForInquiry, DefaultIsNationalCode, ByNationalCode {inputRequest.NationalCode} ByPhoneNumber {inputRequest.PhoneNumber}");
                        break;
                }

                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixRequest}-{ConstVariables.UsersIdentityMediatorName.ToUpper()}", usersIdentityInputRequest.ToSafeJson());
                logger.LogInformation($"UsersIdentityRequestCreated-FlowChangedTo: {ConstVariables.UsersIdentityMediatorName}, ByNationalCode {inputRequest.NationalCode} ByPhoneNumber {inputRequest.PhoneNumber}");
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
using Mediator.Dgt.Pod.SSO.PodBusiness.Models;
using Mediator.Dgt.Pod.SSO.PodBusiness.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.Dgt.Pod.SSO.PodBusiness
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

                var shahkarExtraValue = dispatcherMessage.GetExtraValue<string>(ConstVariables.ShahkarResponse);
                logger.LogInformation($"ShahkarResponse:{shahkarExtraValue}");
                var shahkarResponse = shahkarExtraValue?.JsonDeserialize<ShahkarResponse>();

                var shahkarStatusCode = dispatcherMessage.GetExtraValue<int>(ConstVariables.ShahkarStatusCode);
                var shahkarTryCount = dispatcherMessage.GetExtraValue<int>(ConstVariables.ShahkarTryCount);
                shahkarTryCount--;

                if (dispatcherMessage.ApiOptions[Settings.HasTryCount].ToSafeBool() &&
                    (shahkarStatusCode == (int)HttpStatusCode.RequestTimeout || (shahkarStatusCode >= 500 && shahkarStatusCode <= 599) || shahkarResponse?.Response == ConstVariables.ShahkarError) &&
                    shahkarTryCount > 0)
                {
                    logger.LogInformation($@"Start Shahkar Has TryCount, ByNationalCode {inputRequest.NationalCode} ByPhoneNumber {inputRequest.PhoneNumber}");

                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.SelfCallShahkarMediator);
                    dispatcherMessage.SetExtraValue(ConstVariables.ShahkarTryCount, shahkarTryCount);

                    logger.LogInformation($@"End Shahkar Has TryCount, ShahkarResponseIsTimeOutOrInRange500-FlowChangedTo: {ConstVariables.SelfCallShahkarMediator} ByTryCount {shahkarTryCount}, ByNationalCode {inputRequest.NationalCode} ByPhoneNumber {inputRequest.PhoneNumber}");
                }
                else
                {
                    logger.LogInformation($@"Start Shahkar Not Has TryCount, ByNationalCode {inputRequest.NationalCode} ByPhoneNumber {inputRequest.PhoneNumber}");

                    if (shahkarResponse?.Result == ConstVariables.ShahkarSuccess)
                    {
                        logger.LogInformation($@"Start Shahkar Is Success, ByNationalCode {inputRequest.NationalCode} ByPhoneNumber {inputRequest.PhoneNumber}");

                        inputRequest.IdentityType = "phone_number";
                        var editUserInputRequest = EditUserInputRequest.Create(inputRequest);
                        dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixRequest}-{ConstVariables.EditUserMediator.ToUpper()}", editUserInputRequest.ToSafeJson());
                        logger.LogInformation($"ShahkarResponseIsSuccess-FlowChangedTo: {ConstVariables.EditUserMediator}, ByNationalCode {inputRequest.NationalCode} ByPhoneNumber {inputRequest.PhoneNumber}");
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.EditUserMediator);

                        logger.LogInformation($@"End Shahkar Is Success, ByNationalCode {inputRequest.NationalCode} ByPhoneNumber {inputRequest.PhoneNumber}");
                    }
                    else
                    {
                        logger.LogInformation($@"Start Shahkar Is Unsuccess, ByNationalCode {inputRequest.NationalCode} ByPhoneNumber {inputRequest.PhoneNumber}");

                        var ssoId = dispatcherMessage.GetExtraValue<string>(ConstVariables.UsersIdentitySsoId);
                        var addThingsInputRequest = AddThingsInputRequest.Create(inputRequest, ConstVariables.AddThingsType, ConstVariables.AddThingsOwnerType, ssoId);
                        dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixRequest}-{ConstVariables.AddThingsMediator.ToUpper()}", addThingsInputRequest.ToSafeJson());

                        logger.LogInformation($"End Shahkar Is Unsuccess, ShahkarResponseIsNotSuccess-FlowChangedTo: {ConstVariables.AddThingsMediator}, ByNationalCode {inputRequest.NationalCode} ByPhoneNumber {inputRequest.PhoneNumber}");
                    }
                }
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
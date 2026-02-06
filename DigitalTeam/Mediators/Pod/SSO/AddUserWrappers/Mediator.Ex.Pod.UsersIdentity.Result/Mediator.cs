using Mediator.Ex.Pod.UsersIdentity.Result.Models;
using Mediator.Ex.Pod.UsersIdentity.Result.Models.ResultUsersIdentityModels;
using Mediator.Ex.Pod.UsersIdentity.Result.Shared;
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
using AddUserResult = Mediator.Ex.Pod.UsersIdentity.Result.Models.Result;

namespace Mediator.Ex.Pod.UsersIdentity.Result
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

                var result = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.UsersIdentityMediatorName.ToUpper()}");
                var usersIdentityResult = result.JsonDeserialize<UsersIdentityResult>();

                var usersIdentityState = dispatcherMessage.GetExtraValue<UsersIdentityState>($"{ConstVariables.UsersIdentityState}");
                switch (usersIdentityState)
                {
                    case UsersIdentityState.NationalCode:
                        {
                            if (usersIdentityResult.IsSuccess)
                            {
                                dispatcherMessage.EndPointResponse = AddUserResult.Create(usersIdentityResult).ToSafeJson();
                                logger.LogInformation($"UsersIdentityByNationalCode, HasSuccessEsbResult, ByNationalCode {inputRequest.NationalCode} ByPhoneNumber {inputRequest.PhoneNumber}");
                            }
                            else
                            {
                                dispatcherMessage.IsPreMediationStep = true;
                                dispatcherMessage.SetExtraValue(ConstVariables.UsersIdentityState, UsersIdentityState.PhoneNumber);
                                dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.UsersIdentityOrderMediatorName);
                                logger.LogInformation($"UsersIdentityByNationalCode, NotSuccess-FlowChangedTo: {ConstVariables.UsersIdentityOrderMediatorName}, ByNationalCode {inputRequest.NationalCode} ByPhoneNumber {inputRequest.PhoneNumber}");
                            }

                            break;
                        }
                    case UsersIdentityState.PhoneNumber:
                        {
                            if (usersIdentityResult.IsSuccess)
                            {
                                dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.SelfCallShahkarMediator);
                                logger.LogInformation($"UsersIdentityByPhoneNumber, IsSuccess-FlowChangedTo: {ConstVariables.SelfCallShahkarMediator}, ByNationalCode {inputRequest.NationalCode} ByPhoneNumber {inputRequest.PhoneNumber}");
                            }
                            else
                            {
                                inputRequest.Verify = "false";
                                var addUserInputRequest = AddUserInputRequest.Create(inputRequest);

                                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixRequest}-{ConstVariables.AddUserMediatorName.ToUpper()}", addUserInputRequest.ToSafeJson());
                                logger.LogInformation($"UsersIdentityByPhoneNumber, NotSuccess-FlowChangedTo: {ConstVariables.AddUserMediatorName}, ByNationalCode {inputRequest.NationalCode} ByPhoneNumber {inputRequest.PhoneNumber}");
                                dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.AddUserMediatorName);
                            }

                            dispatcherMessage.IsPreMediationStep = true;

                            break;
                        }
                    default:
                        {
                            if (usersIdentityResult.IsSuccess)
                            {
                                dispatcherMessage.EndPointResponse = AddUserResult.Create(usersIdentityResult).ToSafeJson();
                                logger.LogInformation($"UsersIdentityNotHasDataForInquiry, SuccessEsbResult, ByNationalCode {inputRequest.NationalCode} ByPhoneNumber {inputRequest.PhoneNumber}");
                            }
                            else
                            {
                                dispatcherMessage.IsPreMediationStep = true;
                                dispatcherMessage.SetExtraValue(ConstVariables.UsersIdentityState, UsersIdentityState.PhoneNumber);
                                dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.UsersIdentityOrderMediatorName);
                                logger.LogInformation($"UsersIdentityNotHasDataForInquiry, NotSuccess-FlowChangedTo: {ConstVariables.UsersIdentityOrderMediatorName}, ByNationalCode {inputRequest.NationalCode} ByPhoneNumber {inputRequest.PhoneNumber}");
                            }

                            break;
                        }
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
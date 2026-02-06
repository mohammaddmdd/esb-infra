using Mediator.In.ModernBanking.GetOtp.Request.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.ModernBanking.GetOtp.Request
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                dispatcherMessage.IsPreMediationStep = true;

                switch ((ReturnMode)requestItem.ReturnMode)
                {
                    case ReturnMode.Sms:
                        CreateModernOTPServiceModel(dispatcherMessage, requestItem);
                        dispatcherMessage.MediatorIndex += 2;
                        break;
                    case ReturnMode.Chat:
                    case ReturnMode.SmsAndChat:
                        CreateGetPublicKeyServiceModel(dispatcherMessage, requestItem.MobileNumber);
                        CreateModernOTPServiceModel(dispatcherMessage, requestItem);

                        break;
                    default:
                        break;
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private void CreateModernOTPServiceModel(DispatcherMessage dispatcherMessage, RequestModel requestModel)
        {
            dispatcherMessage.SetExtraValue("OTPRequestModel".ToUpper(), new ModernOtpRequestModel
            {
                CustomerNumber = requestModel.CustomerNumber,
                ReturnMode = requestModel.ReturnMode
            }.ToJson());
        }

        private void CreateGetPublicKeyServiceModel(DispatcherMessage dispatcherMessage, string mobileNumber)
        {
            dispatcherMessage.SetExtraValue("Request-Mediator.In.Pod.GetPublicKey".ToUpper(), new GetPublicKeyRequestModel
            {
                UserIdentityList = new List<UserIdentityList> { new UserIdentityList { UserIdentity = mobileNumber, UserIdentityType = "PhoneNumber" } }
            }.ToJson());
        }
    }
}

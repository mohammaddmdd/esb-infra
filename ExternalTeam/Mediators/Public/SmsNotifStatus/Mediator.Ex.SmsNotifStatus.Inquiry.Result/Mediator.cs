using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.SmsNotifStatus.Inquiry.Result.Models;
using System.Linq;
using System.Collections.Generic;

namespace Mediator.Ex.SmsNotifStatus.Inquiry.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var isActiveSendSmsByChat = false;
                if (dispatcherMessage.ApiOptions.TryGetValue("IsActiveSendSmsByChat", out var IsActiveSendSmsByChatObj) && IsActiveSendSmsByChatObj.ToSafeBool())
                    isActiveSendSmsByChat = true;

                var inquirySmsStatus = dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.EX.SMSNOTIFSTATUS.INQUIRY").JsonDeserialize<ResultEsbSmsStatusInquiry>();
                List<string> smsTypesForInactiveMsgSending = null;

                if (dispatcherMessage.ApiOptions.TryGetValue("Ex-SmsNotifStatus-SmsTypesForInactiveMsgSending", out var typesOfInactive))
                    smsTypesForInactiveMsgSending = typesOfInactive?.ToLower()?.SplitString(",")?.ToList();

                var incommingSmsType = dispatcherMessage.GetExtraValue<string>("IncommingSmsType")?.ToLower();
                bool sendSmsByChat = false;
                if (!inquirySmsStatus.ResultData.IsActiveSms && smsTypesForInactiveMsgSending != null && !string.IsNullOrEmpty(incommingSmsType) && smsTypesForInactiveMsgSending.Contains(incommingSmsType))
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.Ex.PodChat.SendMessage.Proxy", StringComparison.OrdinalIgnoreCase));
                else if (isActiveSendSmsByChat && inquirySmsStatus.ResultData.IsActiveNotif)
                {
                    var mobileNumber = dispatcherMessage.GetExtraValue<string>($"IncommingMobileNumber");
                    var podChatIdentityType = dispatcherMessage.ApiOptions[$"PodChatIdentityType"].ToSafeInt();
                    var podChatIdentityTypeText = UserIdentityTypeMapping.GetValue(podChatIdentityType);
                    var redisKey = $"PodPublicKey:{podChatIdentityTypeText}:{mobileNumber}";

                    var cacheResult = await requestManager.GetCachedRequest(redisKey);
                    sendSmsByChat = !string.IsNullOrEmpty(cacheResult?.Response);
                }

                logger.MediatorInFlowData($@"Sms:{inquirySmsStatus.ResultData.IsActiveSms} Notif:{inquirySmsStatus.ResultData.IsActiveNotif} IsActiveSendSmsByChat:{isActiveSendSmsByChat} SendSmsByChat:{sendSmsByChat}");
                dispatcherMessage.SetExtraValue("SendSmsByChat", sendSmsByChat);
                dispatcherMessage.IsPreMediationStep = true;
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

        private static readonly Dictionary<int, string> UserIdentityTypeMapping = new Dictionary<int, string>()
           {
                {3 ,"PhoneNumber"},{4 ,"UserName"},{5,"Id"},
           };
    }
}

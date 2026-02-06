using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Linq;
using System.Collections.Generic;
using Mediator.Ex.PodChat.SendMessage.Proxy.Models;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.Ex.PodChat.SendMessage.Proxy
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inquirySmsNotifStatus = dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.EX.SMSNOTIFSTATUS.INQUIRY").JsonDeserialize<ResultEsbNotifStatusInquiry>();

                if (inquirySmsNotifStatus.ResultData.IsActiveNotif)
                {
                    var inputRequest = dispatcherMessage.GetExtraValue<string>($"IncommingRequest")?.JsonDeserialize<List<InputRequest>>().First();                    
                    var autorizedMobile = dispatcherMessage.ApiOptions[$"PodChatWhiteListIdentity"]?.SplitString(",").ToList();
                    var reqAutorizedMobile = autorizedMobile?.Intersect(inputRequest.MobileNumbers)?.ToList();
                    var autorizedBotType = dispatcherMessage.ApiOptions[$"PodChatWhiteListSmsType"]?.SplitString(",").ToList();
                    var isAutorizedBotReq = (autorizedBotType != null && autorizedBotType.Any(a => a.Equals(inputRequest.SmsType, StringComparison.OrdinalIgnoreCase)));

                    if (reqAutorizedMobile.Any() || isAutorizedBotReq)
                    {
                        var podChatIdentityType = dispatcherMessage.ApiOptions["PodChatIdentityType"].ToSafeInt();
                        List<string> contactTypes = null;

                        if (reqAutorizedMobile.Any())
                        {
                            inputRequest.MobileNumbers = reqAutorizedMobile;
                            contactTypes = dispatcherMessage.ApiOptions["PodChatWhiteListIdentityContactTypes"]?.SplitString(",").ToList();
                        }
                        else
                        {
                            if (dispatcherMessage.ApiOptions["Ex-PodChat-EnableReqLimit"].ToSafeBool())
                            {
                                var limit = dispatcherMessage.ApiOptions["Ex-PodChat-LimitCounter"].ToSafeInt();
                                var counter = await cacheService.IncrementKey("PodChatLimitCounter");

                                if (counter == limit)
                                    await cacheService.SetKeyExpire("PodChatLimitCounter", TimeSpan.FromSeconds(dispatcherMessage.ApiOptions["Ex-PodChat-LimitTime"].ToSafeInt()));

                                if (counter > limit)
                                {
                                    if (inquirySmsNotifStatus.ResultData.IsActiveSms)
                                    {
                                        FinishStep(dispatcherMessage, dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.POD.SENDSMSBYQUEUE"));
                                        return;
                                    }

                                    throw new MediatorException($"limitSend:{counter}/{limit}", 1662);
                                }
                            }

                            var contactTypeMappings = dispatcherMessage.ApiOptions["PodChatContactSmsTypeMap"]
                                           .SplitString(";").Select(c => c.SplitString(":"))
                                           .ToDictionary(d => d[0].ToLower(), d => d[1].SplitString(",").ToList());

                            if (!contactTypeMappings.TryGetValue(inputRequest.SmsType.ToLower(), out contactTypes))
                                contactTypes = contactTypeMappings.GetValue("default");
                        }

                        var botMappings = dispatcherMessage.ApiOptions["PodChatBotSmsTypeMap"].SplitString(",")
                                            .Select(map => map.SplitString(":"))
                                            .ToDictionary(key => key[0].ToLower(), value => value[1]);

                        if (!botMappings.TryGetValue(inputRequest.SmsType.ToLower(), out var botId))
                            botId = botMappings.GetValue("default");

                        List<CreateThreadSendMessagePodChat> internalRequest = null;
                        var smsBody = dispatcherMessage.GetExtraValue<string>("SendSmsByChatMessage");

                        var isActiveSendSmsByChat = false;
                        if (dispatcherMessage.ApiOptions.TryGetValue("IsActiveSendSmsByChat", out var IsActiveSendSmsByChatObj) && IsActiveSendSmsByChatObj.ToSafeBool())
                            isActiveSendSmsByChat = true;

                        if (isActiveSendSmsByChat && !string.IsNullOrEmpty(smsBody))
                        {
                            internalRequest = new List<CreateThreadSendMessagePodChat>();
                            foreach (var contactType in contactTypes)
                            {
                                if (contactType.Contains(dispatcherMessage.ApiOptions["BankName"].ToString(), StringComparison.OrdinalIgnoreCase))
                                    internalRequest.Add(CreateThreadSendMessagePodChat.Create(inputRequest, podChatIdentityType, botId, contactType, smsBody));
                                else
                                    internalRequest.Add(CreateThreadSendMessagePodChat.Create(inputRequest, podChatIdentityType, botId, contactType));
                            }
                        }
                        else
                            internalRequest = contactTypes?.Select(s => CreateThreadSendMessagePodChat.Create(inputRequest, podChatIdentityType, botId, s)).ToList();

                        dispatcherMessage.SecondaryBodyBytes = internalRequest.ToSafeJson().ConvertToBytes();
                        dispatcherMessage.HttpMethod = HttpMethodType.Post;
                        return;
                    }
                }

                FinishStep(dispatcherMessage, dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.POD.SENDSMSBYQUEUE"));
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dispatcherMessage.EndPointResponse = dispatcherMessage.StatusCode == HttpStatusCode.OK
                ? Result.Set(await requestManager.GetResultMessageByRsCode(1)).ToSafeJson()
                : Result.Set(await requestManager.GetResultMessageByRsCode(0)).ToSafeJson();
            dispatcherMessage.ContentType = "application/json";
        }

        private void FinishStep(DispatcherMessage dispatcherMessage, string response)
        {
            dispatcherMessage.EndPointResponse = response;
            dispatcherMessage.ContentType = "application/json";
            dispatcherMessage.FlowState = false;
        }
    }
}

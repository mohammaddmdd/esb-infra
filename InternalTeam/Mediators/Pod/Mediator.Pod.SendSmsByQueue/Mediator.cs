using System.Net;
using Apache.NMS;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Pod.SendSmsByQueue
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.BodyBytes.ConvertToString();
                body = body.StartsWith('[') ? body : '[' + body + ']';
                var reqModel = body.JsonDeserialize<List<RequestModel>>();
                var bankName = dispatcherMessage.ApiOptions["BankName"];

                var bankNamesForQueue = new List<string>();

                if (!dispatcherMessage.ApiOptions.TryGetValue("Ex-SendSmsByQueue-BankNamesList", out var bankNames) || string.IsNullOrWhiteSpace(bankNames))
                    bankNamesForQueue.Add("Pasargad");
                else
                    bankNamesForQueue = bankNames.SplitString(",").ToList();

                foreach (var item in reqModel)
                    if (item.IsBadRequest(bankName, bankNamesForQueue, dispatcherMessage))
                        throw new MediatorException("Check Input", 1038);

                reqModel.ForEach(a => a.Scheduler = a.Scheduler == "{}" ? null : a.Scheduler);

                if (dispatcherMessage.ApiOptions.TryGetValue("ValidSmsTypesForSendByQueue", out var validSmsTypeStr) && !string.IsNullOrWhiteSpace(validSmsTypeStr))
                {
                    var validSmsTypes = validSmsTypeStr.SplitString(",");
                    if (validSmsTypes.Any(s => s.Equals(reqModel[0].SmsType, StringComparison.OrdinalIgnoreCase)))
                        dispatcherMessage.MediatorNamespaces.Remove("Mediator.SendSmsByDbRequest");
                    else
                    {
                        dispatcherMessage.IsPreMediationStep = true;
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.SendSmsByDbRequest", StringComparison.OrdinalIgnoreCase));
                        return;
                    }
                }
                else
                {
                    if (bankNamesForQueue.Any(x => string.Equals(x, bankName, StringComparison.OrdinalIgnoreCase)))
                        dispatcherMessage.MediatorNamespaces.Remove("Mediator.SendSmsByDbRequest");
                    else
                    {
                        dispatcherMessage.IsPreMediationStep = true;
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.SendSmsByDbRequest", StringComparison.OrdinalIgnoreCase));
                        return;
                    }
                }

                logger.MediatorInFlowData($"Count Mobile:{reqModel[0].MobileNumbers.Count}");
                dispatcherMessage.IsSyncQueueRequest = dispatcherMessage.ApiOptions["PodSmsRequestIsSync"].ToSafeBool();


                var isActiveSendSmsByChat = false;
                if (dispatcherMessage.ApiOptions.TryGetValue("IsActiveSendSmsByChat", out var IsActiveSendSmsByChatObj) && IsActiveSendSmsByChatObj.ToSafeBool())
                    isActiveSendSmsByChat = true;

                if (isActiveSendSmsByChat)
                {
                    var sendSmsByChat = dispatcherMessage.GetExtraValue<bool>("SendSmsByChat");
                    if (sendSmsByChat)
                    {
                        string ssoId = null;
                        string headerSsoId = null;

                        if (dispatcherMessage.RequestHeaders.TryGetValue("PodToken", out var headerSsoIds) && headerSsoIds.Any() && !string.IsNullOrEmpty(headerSsoIds.FirstOrDefault()))
                            headerSsoId = headerSsoIds.FirstOrDefault();

                        if (string.IsNullOrEmpty(headerSsoId) && dispatcherMessage.ApiOptions.TryGetValue("Ex-PodChat-SsoId", out var configSsoId))
                            ssoId = configSsoId;

                        var smsMessage = SendSmsByChatFirstWrapper.Create(dispatcherMessage.RequestId, dispatcherMessage, reqModel[0], ssoId);

                        dispatcherMessage.SetExtraValue("SendSmsByChatMessage", smsMessage.ToSafeJson());
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.Ex.PodChat.SendMessage.Proxy", StringComparison.OrdinalIgnoreCase));
                        dispatcherMessage.IsPreMediationStep = true;
                        logger.LogInformation($"SendSmsByPodChat");
                        return;
                    }
                }

                logger.LogInformation($"SendSmsByPodActive");
                string headerPodToken = null;
                if (dispatcherMessage.RequestHeaders.TryGetValue("PodToken", out var headerPodTokens) && headerPodTokens.Any() && !string.IsNullOrEmpty(headerPodTokens.FirstOrDefault()))
                    headerPodToken = headerPodTokens.FirstOrDefault();
                
                var content = reqModel[0].CreatePodRequest(dispatcherMessage.RequestId, dispatcherMessage, headerPodToken);
                var readQueue = (dispatcherMessage.ApiOptions.TryGetValue("Ex-SendSmsByQueue-ReadQueue", out var exReadQueue) && !string.IsNullOrWhiteSpace(exReadQueue)) ?
                                exReadQueue : $"{dispatcherMessage.ApiOptions["BankName"]}Out";

                var writeQueue = (dispatcherMessage.ApiOptions.TryGetValue("Ex-SendSmsByQueue-WriteQueue", out var exWriteQueue) && !string.IsNullOrWhiteSpace(exWriteQueue)) ?
                                exWriteQueue : $"{dispatcherMessage.ApiOptions["BankName"]}In";

                var deliveryMode = (dispatcherMessage.ApiOptions.TryGetValue("PodActiveMqDeliveryMode", out var exDeliveryMode) && !string.IsNullOrWhiteSpace(exDeliveryMode))
                    ? exDeliveryMode == "Persistent" ? MsgDeliveryMode.Persistent : MsgDeliveryMode.NonPersistent : MsgDeliveryMode.NonPersistent;

                dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                  requestId: dispatcherMessage.RequestId,
                  connectionName: "ActiveMqPod",
                  connectionUriString: dispatcherMessage.GetEndPoint(),
                  content: content.ConvertToBytes(),
                  writeQueue: writeQueue,
                  readQueue: readQueue,
                  isAsync: true,
                  requestTimeout: null,
                  consumerListenerIsActive: true,
                  readWriteMode: QueueRequestReadWrite.ByteMessage,
                  acknowledgementMode: AcknowledgementMode.AutoAcknowledge,
                  username: dispatcherMessage.ApiOptions["PodActiveMqUserName"],
                  password: dispatcherMessage.ApiOptions["PodActiveMqPassword"],
                  deliveryMode: deliveryMode);

                logger.MediatorInFlowData($"Body:{content}");
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception e)
            {
                logger.MediatorInFlowCatch(e.Message, e);
                throw new MediatorException(e.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.EndPointResponse = dispatcherMessage.StatusCode == HttpStatusCode.OK
                ? ResponseModel.Set(await requestManager.GetResultMessageByRsCode(1)).ToSafeJson()
                : ResponseModel.Set(await requestManager.GetResultMessageByRsCode(0)).ToSafeJson();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
            }
            catch (Exception e)
            {
                logger.MediatorInFlowCatch(e.Message, e);
                throw new MediatorException(e.Message, 0);
            }
        }
    }
}
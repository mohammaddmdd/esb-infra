using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Mediator.Ex.PodChat.CreateThread.SmsByQueue.Result.Models;
using Mediator.Ex.PodChat.CreateThread.SmsByQueue.Result.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Linq;

namespace Mediator.Ex.PodChat.CreateThread.SmsByQueue.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var internalInputThreadBody = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.EX.PODCHAT.CREATETHREAD");
                var internalInputThread = internalInputThreadBody.JsonDeserialize<InputRequestInternalThread>();

                if (internalInputThread.IsSuccess)
                {
                    var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                    var autorizedMobile = dispatcherMessage.ApiOptions[$"PodChatWhiteListIdentity"]?.SplitString(",").ToList();
                    var reqAutorizedMobile = autorizedMobile?.Intersect(inputRequest.Identities)?.ToList();

                    if (dispatcherMessage.ApiOptions["Ex-PodChat-EnableSendMessage"].ToSafeBool() || reqAutorizedMobile.Any())
                    {
                        var internalInputKey = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.EX.IN.POD.GETPUBLICKEY.SMSBYQUEUE.RESULT")?.JsonDeserialize<InputRequestInternalGetKey>();

                        var outputRequest = OutputRequest.Set(inputRequest, internalInputKey, internalInputThread);

                        dispatcherMessage.SetExtraValue($@"REQUEST-MEDIATOR.EX.PODCHAT.SENDMESSAGE", outputRequest.ToJson());
                        dispatcherMessage.IsPreMediationStep = true;
                        return;
                    }
                }

                dispatcherMessage.EndPointResponse = internalInputThreadBody;
                dispatcherMessage.ContentType = "application/json";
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

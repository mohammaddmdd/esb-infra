using Mediator.In.Pod.SentToChat.Request.Models;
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

namespace Mediator.In.Pod.SentToChat.Request
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var publicKeyResponseContent = dispatcherMessage.GetExtraValue<string>("Response-Mediator.In.Pod.GetPublicKey".ToUpper());
                var modernResponseContent = dispatcherMessage.GetExtraValue<string>("OTPResponseModel".ToUpper());

                if (string.IsNullOrEmpty(publicKeyResponseContent))
                {
                    var response = modernResponseContent.JsonDeserialize<ModernResultModel>();
                    CreateResult(dispatcherMessage, response.Message, response.RsCode);
                }
                else
                {
                    var publicKeyResponse = publicKeyResponseContent.JsonDeserialize<PublicKeyResultModel>();
                    var modernResponse = modernResponseContent.JsonDeserialize<ModernResultModel>();

                    if (!publicKeyResponse.IsSuccess)
                        CreateResult(dispatcherMessage, publicKeyResponse.Message, publicKeyResponse.RsCode);
                    else if (!modernResponse.IsSuccess)
                        CreateResult(dispatcherMessage, modernResponse.Message, modernResponse.RsCode);
                    else
                    {
                        var publicKeyResult = publicKeyResponse.ResultData.FirstOrDefault();
                        var chatModel = new ChatRequestModel()
                        {
                            PublicKey = publicKeyResult.PublicKey,
                            Identities = new List<string> { publicKeyResult.UserIdentity },
                            IdentityType = 3,
                            KeyId = publicKeyResult.KeyId,
                            MessageBody = string.Format(dispatcherMessage.StaticValues["MessageBody"], modernResponse?.ResultData?.Otp),
                            PodChatBotType = dispatcherMessage.StaticValues["PodChatBotType"]
                        };
                        dispatcherMessage.SetExtraValue("Request-Mediator.Ex.PodChat.CreateThreadSendMessageEnc".ToUpper(), chatModel.ToJson());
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
                throw new MediatorException(ex.Message, 0);
            }
        }

        private void CreateResult(DispatcherMessage dispatcherMessage, string message, int rscode)
        {
            dispatcherMessage.EndPointResponse = new ResultModel
            {
                IsSuccess = rscode == 1,
                Message = message,
                RsCode = rscode
            }.ToJson();

            dispatcherMessage.FlowState = false;
        }
    }
}

using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.PodChat.SendMessage.Harim.Order.Shared;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.PodChat.SendMessage.Harim.Order.Models;
using System.Linq;

namespace Mediator.Ex.PodChat.SendMessage.Harim.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var haveNotification = dispatcherMessage.GetExtraValue<bool>(HarimOrderConsts.HasNotification);
                var generateOtp = dispatcherMessage.GetExtraValue<string>($"{HarimOrderConsts.Response}-{HarimOrderConsts.GenerateOtpMediatorName}");
                var generateOtpResponse = generateOtp.JsonDeserialize<GenerateOtpResponse>();

                if (haveNotification && generateOtpResponse.IsSuccess)
                {
                    var internalExtraResponse = dispatcherMessage.GetExtraValue<string>($"{HarimOrderConsts.Response}-{HarimOrderConsts.InternalPodPublicKeyMediatorName}");
                    var internalResponse = internalExtraResponse.JsonDeserialize<InternalPodPublicKeyResponse>().ResultData.First();

                    var podChatIdentityType = dispatcherMessage.StaticValues[$"{HarimOrderConsts.ChatIdentityType}"].ToSafeInt();
                    var podChatBotOtp = dispatcherMessage.StaticValues[$"{HarimOrderConsts.PodChatBotOtp}"];
                    var bodyPattern = dispatcherMessage.StaticValues[$"{HarimOrderConsts.OtpDescription}"];

                    var body = !string.IsNullOrEmpty(bodyPattern)
                        ? string.Format(bodyPattern, generateOtpResponse.Otp)
                        : generateOtpResponse.Otp;

                    var controlOtp = CreateThreadSendMessageEncInputRequest.Create(body, internalResponse, podChatBotOtp, podChatIdentityType);
                    dispatcherMessage.SetExtraValue($"{HarimOrderConsts.Request}-{HarimOrderConsts.CreateThreadSendMessageEncMediatorName}", controlOtp.ToJson());
                    dispatcherMessage.IsPreMediationStep = true;
                }
                else
                {
                    dispatcherMessage.EndPointResponse = Result.Create(generateOtpResponse).ToSafeJson();
                    dispatcherMessage.ContentType = HarimOrderConsts.JsonContentType;
                    dispatcherMessage.FlowState = false;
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

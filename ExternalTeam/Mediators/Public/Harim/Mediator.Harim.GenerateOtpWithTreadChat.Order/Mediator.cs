using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Harim.GenerateOtpWithTreadChat.Order.Models;
using Mediator.Harim.GenerateOtpWithTreadChat.Order.Shared;

namespace Mediator.Harim.GenerateOtpWithTreadChat.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();

                if (inputRequest.GetOtpType != (int)OtpType.SMS)
                    dispatcherMessage.SetExtraValue(TreadChatConsts.HasNotification, true);

                dispatcherMessage.IsPreMediationStep = true;
                var generateOtp = GenerateOtpInputRequest.Create(inputRequest);
                var outputRequest = OutputRequest.Create(inputRequest);
                dispatcherMessage.SetExtraValue($"{TreadChatConsts.Request}-{TreadChatConsts.GenerateOtpMediatorNameExtra}", generateOtp.ToSafeJson());
                dispatcherMessage.SetExtraValue($"{TreadChatConsts.CardHolderAuthReq}", outputRequest.ToSafeJson());
                dispatcherMessage.SetExtraValue($"{TreadChatConsts.NoCheckFlowState}", true);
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

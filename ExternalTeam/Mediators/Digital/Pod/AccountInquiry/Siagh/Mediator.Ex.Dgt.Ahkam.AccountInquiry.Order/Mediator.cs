using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.Dgt.Ahkam.AccountInquiry.Order.Shared;
using Mediator.Ex.Dgt.Ahkam.AccountInquiry.Order.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Dgt.Ahkam.AccountInquiry.Order.Helpers;

namespace Mediator.Ex.Dgt.Ahkam.AccountInquiry.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);
                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = PodAccountInquiryOrderConsts.JsonContentType;
                dispatcherMessage.SetExtraValue($"{PodAccountInquiryOrderConsts.Request}-{PodAccountInquiryOrderConsts.DigitalMediatorName}", outputRequest.ToJson());
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, 0);
            }
        }
    }
}
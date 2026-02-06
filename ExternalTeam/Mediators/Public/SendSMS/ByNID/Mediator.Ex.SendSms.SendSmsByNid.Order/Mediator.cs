using Mediator.Ex.SendSms.SendSmsByNid.Order.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Ex.SendSms.SendSmsByNid.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes?.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();

                dispatcherMessage.SetExtraValue($"SendSmsByNid-SmsType", inputRequest.SmsType);
                dispatcherMessage.SetExtraValue($"SendSmsByNid-Message", inputRequest.Message);

                var smsRequestNationalIdList = inputRequest.NationalId?.Select(n => OutputRequest.Set(n)).ToList();
                dispatcherMessage.BodyBytes = smsRequestNationalIdList.ToJson().ConvertToBytes();

                dispatcherMessage.ContentType = "application/json";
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

    }
}

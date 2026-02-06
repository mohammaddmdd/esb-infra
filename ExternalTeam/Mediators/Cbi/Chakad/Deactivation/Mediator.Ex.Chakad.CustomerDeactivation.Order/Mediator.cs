using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Chakad.CustomerDeactivation.Order.Models;
using Mediator.Ex.Chakad.CustomerDeactivation.Order.Shared;

namespace Mediator.Ex.Chakad.CustomerDeactivation.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();
                var searchCustomerByNumbers = new List<OutputRequest>();
                if (string.IsNullOrWhiteSpace(inputRequest.OrganizationNationalCode))
                    searchCustomerByNumbers.Add(OutputRequest.Create(nationalCode: inputRequest.CustomerNationalCode));
                else
                {
                    searchCustomerByNumbers.Add(OutputRequest.Create(nationalCode: inputRequest.CustomerNationalCode));
                    searchCustomerByNumbers.Add(OutputRequest.Create(nationalCode: inputRequest.OrganizationNationalCode));
                }

                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.ContentType = CustomerDeactivationConst.JsonContentType;
                dispatcherMessage.SetExtraValue($"{CustomerDeactivationConst.Request}-{CustomerDeactivationConst.QueueMediatorName}", searchCustomerByNumbers.ToSafeJson().ConvertToBytes());
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}

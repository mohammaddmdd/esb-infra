using System;
using System.Linq;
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
using Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Order.Models;
using Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Order.Shares;

namespace Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();
                var searchCustomerByNumbers = new List<SearchCustomerByNumberInputRequest>();
                if (inputRequest.CustomerNumbers != null && inputRequest.CustomerNumbers.Any())
                    foreach (var customerNumber in inputRequest.CustomerNumbers)
                        searchCustomerByNumbers.Add(SearchCustomerByNumberInputRequest.Create(customerNumber: customerNumber));
                else
                    foreach (var nationalCode in inputRequest.NationalCodes)
                        searchCustomerByNumbers.Add(SearchCustomerByNumberInputRequest.Create(nationalCode: nationalCode));

                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.QueueMediatorName}", searchCustomerByNumbers.ToSafeJson().ConvertToBytes());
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

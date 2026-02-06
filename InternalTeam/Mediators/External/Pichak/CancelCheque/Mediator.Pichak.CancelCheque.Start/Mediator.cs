using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Pichak.CancelCheque.Start
{
    class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try { 
            var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
            dispatcherMessage.IsPreMediationStep = true;

            var customerNumberList = new List<string>();
            var canceller = dispatcherMessage.GetExtraValue<string>("Canceller");
            if (string.IsNullOrEmpty(request.Canceller) && string.IsNullOrEmpty(canceller))
            {
                var customerNumber = dispatcherMessage.GetExtraValue<string>("CustomerNumber");
                if (string.IsNullOrEmpty(customerNumber))
                {
                    if (string.IsNullOrEmpty(request.NationalIdCanceller))
                        throw new MediatorException("NationalIdCanceller or Canceller must have value", 1038);
                    else
                    {
                        if (!double.TryParse(request.NationalIdCanceller, out _))
                            throw new MediatorException("NationalIdCanceller is not Numeric", 1038);
                        dispatcherMessage.SetExtraValue("NationalId", request.NationalIdCanceller);
                        dispatcherMessage.SetExtraValue("RepeatPrevStep", true);
                        return;
                    }
                }
                else
                {
                    request.Canceller = customerNumber;
                    dispatcherMessage.SetExtraValue("Canceller", customerNumber);
                    dispatcherMessage.SetExtraValue("CustomerNumber", string.Empty);
                    dispatcherMessage.SetExtraValue("CustomerInformation", string.Empty);
                    customerNumberList.Add(request.Canceller);
                }
            }
            else
            {
                request.Canceller = string.IsNullOrEmpty(request.Canceller) ? canceller : request.Canceller;
                if (!double.TryParse(request.Canceller, out _))
                    throw new MediatorException("Canceller is not Numeric", 1038);
                if (!customerNumberList.Any(x => x == request.Canceller))
                    customerNumberList.Add(request.Canceller);
            }

            if (!string.IsNullOrEmpty(request.CancellerAgent))
            {
                if (!double.TryParse(request.CancellerAgent, out _))
                    throw new MediatorException("CancellerAgent Agent is not Numeric", 1038);
                customerNumberList.Add(request.CancellerAgent);
            }
            else
            {
                var customerNumber = dispatcherMessage.GetExtraValue<string>("CustomerNumber");
                if (string.IsNullOrEmpty(customerNumber))
                {
                    if (!string.IsNullOrEmpty(request.NationalIdCancellerAgent))
                    {
                        if (!double.TryParse(request.NationalIdCancellerAgent, out _))
                            throw new MediatorException("NationalIdCancellerAgent is not Numeric", 1038);
                        dispatcherMessage.SetExtraValue("NationalId", request.NationalIdCancellerAgent);
                        dispatcherMessage.SetExtraValue("RepeatPrevStep", true);
                        return;
                    }
                }
                else
                {
                    request.CancellerAgent = customerNumber;
                    dispatcherMessage.SetExtraValue("CustomerNumber", string.Empty);
                    dispatcherMessage.SetExtraValue("CustomerInformation", string.Empty);
                    customerNumberList.Add(request.CancellerAgent);
                }
            }

            dispatcherMessage.SetExtraValue("RepeatPrevStep", false);
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.SearchCustomerByNumber");
            dispatcherMessage.SetExtraValue("CustomerNumberList", customerNumberList);
            dispatcherMessage.SetExtraValue("ChequeData", request.ToJson());
            dispatcherMessage.SetExtraValue("CustomerDetailsList", new List<string>());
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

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

namespace Mediator.Pichak.BatchAcceptCheque.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try { 
            var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

            dispatcherMessage.IsPreMediationStep = true;

            var srtCustomerInfo = dispatcherMessage.GetExtraValue<string>("CustomerInformation");
            if (string.IsNullOrEmpty(srtCustomerInfo))
            {
                var (isSuccess, errorMessage) = IsBadRequest(request);
                if (isSuccess)
                    throw new MediatorException(errorMessage, 1038);
            }

            var customerNumberList = new List<string>();

            var acceptor = dispatcherMessage.GetExtraValue<string>("Acceptor");
            if (string.IsNullOrEmpty(request.Acceptor) && string.IsNullOrEmpty(acceptor))
            {
                var customerNumber = dispatcherMessage.GetExtraValue<string>("CustomerNumber");
                if (string.IsNullOrEmpty(customerNumber))
                {
                    if (string.IsNullOrEmpty(request.NationalIdAcceptor))
                        throw new MediatorException("NationalIdAcceptor or Acceptor must have value", 1038);
                    else
                    {
                        if (!double.TryParse(request.NationalIdAcceptor, out _))
                            throw new MediatorException("NationalIdAcceptor is not Numeric", 1038);
                        dispatcherMessage.SetExtraValue("NationalId", request.NationalIdAcceptor);
                        dispatcherMessage.SetExtraValue("RepeatPrevStep", true);
                        return;
                    }
                }
                else
                {
                    request.Acceptor = customerNumber;
                    dispatcherMessage.SetExtraValue("Acceptor", customerNumber);
                    dispatcherMessage.SetExtraValue("CustomerNumber", string.Empty);
                    dispatcherMessage.SetExtraValue("CustomerInformation", string.Empty);
                    customerNumberList.Add(request.Acceptor);
                }
            }
            else
            {
                request.Acceptor = string.IsNullOrEmpty(request.Acceptor) ? acceptor : request.Acceptor;
                if (!double.TryParse(request.Acceptor, out _))
                    throw new MediatorException("Acceptor is not Numeric", 1038);
                if (!customerNumberList.Any(x => x == request.Acceptor))
                    customerNumberList.Add(request.Acceptor);
            }

            if (!string.IsNullOrEmpty(request.AcceptorAgent))
            {
                if (!double.TryParse(request.AcceptorAgent, out _))
                    throw new MediatorException("Acceptor Agent is not Numeric", 1038);
                customerNumberList.Add(request.AcceptorAgent);
            }
            else
            {
                var customerNumber = dispatcherMessage.GetExtraValue<string>("CustomerNumber");
                if (string.IsNullOrEmpty(customerNumber))
                {
                    if (!string.IsNullOrEmpty(request.NationalIdAcceptorAgent))
                    {
                        if (!double.TryParse(request.NationalIdAcceptorAgent, out _))
                            throw new MediatorException("NationalIdAcceptorAgent is not Numeric", 1038);
                        dispatcherMessage.SetExtraValue("NationalId", request.NationalIdAcceptorAgent);
                        dispatcherMessage.SetExtraValue("RepeatPrevStep", true);
                        return;
                    }
                }
                else
                {
                    request.AcceptorAgent = customerNumber;
                    dispatcherMessage.SetExtraValue("CustomerNumber", string.Empty);
                    dispatcherMessage.SetExtraValue("CustomerInformation", string.Empty);
                    customerNumberList.Add(request.AcceptorAgent);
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

        private (bool isSuccess, string message) IsBadRequest(RequestModel model)
        {
            bool isSuccess = false;
            string message = string.Empty;

            if (model.Accept < 0 || model.Accept >= 2)
            {
                isSuccess = true;
                message += "Invalid Accept value in input model";
            }
            return (isSuccess, message);
        }


    }
}

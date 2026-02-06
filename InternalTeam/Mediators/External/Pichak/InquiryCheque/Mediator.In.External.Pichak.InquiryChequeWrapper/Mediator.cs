using Mediator.In.External.Pichak.InquiryChequeWrapper.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.In.External.Pichak.InquiryChequeWrapper
{
    class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var customerDetail = dispatcherMessage.GetExtraValue<string>("CustomerDetails");
                var customer = ExtractCustomerModel(customerDetail);
                var requestModel = ExtractInquiryCheck(dispatcherMessage.GetExtraValue<string>("InquiryChequeRequest"));
                var pichakReq = PichakRequestModel.Set(requestModel, customer).ToJson();

                dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.PICHAK.INQUIRYCHEQUE", pichakReq);
                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        #region Private Method
        private CustomerModel ExtractCustomerModel(string customerDetails)
        {
            var customerDetail = customerDetails.JsonDeserialize<CustomerModel>();
            if (!customerDetail?.IsSuccess ?? true)
                throw new MediatorException("InvalidCustomer", customerDetail?.RsCode ?? 0);

            return customerDetail;
        }

        private RequestModel ExtractInquiryCheck(string requestModelJson)
        {
            var requestModel = requestModelJson.JsonDeserialize<RequestModel>();
            if (requestModel == null)
                throw new MediatorException("InvalidinquiryCheque", 0);

            return requestModel;
        }
        #endregion
    }
}

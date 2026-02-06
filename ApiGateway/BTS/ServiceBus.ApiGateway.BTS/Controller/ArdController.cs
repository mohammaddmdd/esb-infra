using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;
using ServiceBus.ApiGateway.BTS.Contracts.ArdPayments.Commands;
using ServiceBus.ApiGateway.BTS.Contracts.ArdPayments.DTOs;
using ServiceBus.ApiGateway.BTS.Contracts.ArdPayments.Filters;
using ServiceBus.ApiGateway.BTS.Contracts.ArdPayments.Services;

namespace ServiceBus.ApiGateway.BTS.Controller
{
    [Route("BTM/Ard")]
    [Route("BTS/Ard")]
    [ApiController]
    public class ArdController : ControllerBase
    {
        #region properties & constructors
        private readonly IArdPaymentCommandServices _ardPaymentCommandServices;
        private readonly IArdPaymentQueryServices _ardPaymentQueryServices;

        public ArdController(
            IArdPaymentCommandServices ardPaymentCommandServices,
            IArdPaymentQueryServices ardPaymentQueryServices)
        {
            _ardPaymentCommandServices = ardPaymentCommandServices;
            _ardPaymentQueryServices = ardPaymentQueryServices;
        }
        #endregion

        [Route("AddUpdateInvoice")]
        [HttpPost]
        public async Task<ApiResult<DateTime>> AddUpdateInvoice(AddOrUpdateArdPaymentInvoiceCommand command)
        {
            return await _ardPaymentCommandServices.AddUpdateInvoice(command);
        }

        [HttpPost]
        [Route(template: "GetInvoice")]
        public async Task<ApiResult<ArdPaymentInvoiceDTO>> GetInvoice(ArdPaymentInvoiceFilter filter)
        {
            return await _ardPaymentQueryServices.GetInvoice(filter);
        }


        [HttpPost]
        [Route("CancelTransaction")]
        public async Task<ApiResult<ArdPaymentInvoiceDTO>> CancelTransaction(AddOrUpdateArdPaymentInvoiceCommand command)
        {
            return await _ardPaymentCommandServices.CancelTransaction(command);
        }


    }
}
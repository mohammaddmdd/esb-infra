using System;
using System.Threading.Tasks;
using BTM.Domain.ArdPayments.Entities;
using BTM.Domain.ArdPayments.Repositories;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTS.ApplicationService._0_Shared;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;
using ServiceBus.ApiGateway.BTS.Contracts.ArdPayments.DTOs;
using ServiceBus.ApiGateway.BTS.Contracts.ArdPayments.Filters;
using ServiceBus.ApiGateway.BTS.Contracts.ArdPayments.Services;
using ServiceBus.ApiGateway.Core.Business.Enums;
using SharedLibrary_Temp;

namespace ServiceBus.ApiGateway.BTS.ApplicationService.ArdPayments.Services
{
    public class ArdPaymentQueryServices : IArdPaymentQueryServices
    {
        #region properties & constructors

        private readonly ILogger<ArdPaymentQueryServices> _logger;
        private readonly IMapper _mapper;
        private readonly IArdPaymentInvoiceQueryRepository _ardPaymentInvoiceRepository;

        public ArdPaymentQueryServices(
            ILogger<ArdPaymentQueryServices> logger,
            IArdPaymentInvoiceQueryRepository ardPaymentInvoiceRepository,
            IMapper mapper)
        {
            _logger = logger;
            _ardPaymentInvoiceRepository = ardPaymentInvoiceRepository;
            _mapper = mapper;
        }

        #endregion

        public async Task<ApiResult<ArdPaymentInvoiceDTO>> GetInvoice(ArdPaymentInvoiceFilter filter)
        {
            _logger.LogInformation(message: "Tid-" + filter?.TokenId + $" Try to GetInv req: {filter.ToJson()}");
            ApiResult<ArdPaymentInvoiceDTO> result;
            try
            {
                if (filter != null)
                {
                    var invoice = await _ardPaymentInvoiceRepository.GetInvoiceAndItsItemsByTokenId(filter.TokenId);
                    if (invoice == null)
                        result = await ApiResultFailed<ArdPaymentInvoiceDTO>.Create(message: "اطلاعات ورودي اشتباه مي باشد", rsCode: 1038);
                    else
                    {
                        if (invoice.TransferState == (short)ArdInvoiceTransferState.InvoiceRegistered && invoice.TokenExpDate < DateTime.Now)
                            invoice.TransferState = (short)ArdInvoiceTransferState.TokenExpired;

                        var invoiceDto = _mapper.Map<ArdPaymentInvoiceDTO, ArdPaymentInvoice>(invoice);
                        if (invoice.TransferState == (short)ArdInvoiceTransferState.TransferFailed)
                        {

                            var lastTrx = await _ardPaymentInvoiceRepository.GetLastTransactionForFailedInvoice(invoice.TokenId);

                            if (lastTrx != null && !string.IsNullOrWhiteSpace(value: lastTrx.Message))
                                result = await ApiResultSuccess<ArdPaymentInvoiceDTO>.Create(data: invoiceDto, message: lastTrx.Message);
                            else
                                result = await ApiResultSuccess<ArdPaymentInvoiceDTO>.Create(data: invoiceDto);
                        }
                        else
                            result = await ApiResultSuccess<ArdPaymentInvoiceDTO>.Create(data: invoiceDto);
                    }
                }
                else
                    result = await ApiResultFailed<ArdPaymentInvoiceDTO>.Create(message: "اطلاعات ورودي اشتباه مي باشد", rsCode: 1038);
            }
            catch (Exception ex)
            {
                _logger.LogError(exception: ex, message: $"Tid- {filter?.TokenId} - {ex.Message}");
                result = await ApiResultFailed<ArdPaymentInvoiceDTO>.Create();
            }

            _logger.LogInformation(message: $"Tid- {filter?.TokenId} - GetInv finished. res:{result?.RsCode}");

            return result;
        }

        
    }
}

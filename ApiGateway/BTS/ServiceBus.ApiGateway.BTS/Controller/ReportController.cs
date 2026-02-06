using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;
using ServiceBus.ApiGateway.BTS.Contracts.AsyncRequests.Query;
using ServiceBus.ApiGateway.BTS.Contracts.AsyncRequests.Query.FilterModels;
using ServiceBus.ApiGateway.BTS.Contracts.DepositStateChangesTransactions;
using ServiceBus.ApiGateway.BTS.Contracts.PayaTransactions;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions.Filters;
using ServiceBus.ApiGateway.BTS.Contracts.TransferCardToCards;

namespace ServiceBus.ApiGateway.BTS.Controller
{
    [Route("BTM/Report")]
    [Route("BTS/Report")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        #region properties & constructors
        private readonly IAsyncRequestQueryServices _asyncRequestQueryService;
        private readonly ITransactionQueryServices _transactionCommandServices;
        private readonly IPayaTranasctinServices _payaTransactionServices;
        private readonly ITransferCardServices _transferCardServices;
        private readonly IDepositStateChangesTransactionServices _depositStateChangesTransactionServices;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ReportController(IAsyncRequestQueryServices requestQueryService,
            ITransactionQueryServices transactionServices,
            IPayaTranasctinServices payaTransactionServices,
            ITransferCardServices transferCardServices,
            IDepositStateChangesTransactionServices depositStateChangesTransactionServices, 
            IHttpContextAccessor httpContextAccessor )
        {
            _asyncRequestQueryService = requestQueryService;
            _transactionCommandServices = transactionServices;
            _payaTransactionServices = payaTransactionServices;
            _transferCardServices = transferCardServices;
            _depositStateChangesTransactionServices = depositStateChangesTransactionServices;
            _httpContextAccessor = httpContextAccessor;
        }
        #endregion

        [Route("AsyncReqReport")]
        [HttpPost]
        public async Task<ApiResult<object>> AsyncReqReport(AsyncRequestFilter filter)
        {

            var result = await _asyncRequestQueryService.GetAsync(filter);
            if (_httpContextAccessor != null)
                _httpContextAccessor.HttpContext.Response.Headers.Add("SettleType", new StringValues(result.Item2));

            return  result.Item1 ;
        }

        [Route("InquiryTransactionStatus")]
        [HttpPost]
        public async Task<ApiResult<bool>> InquiryTransactionStatus(TransactionIdFilter filter)
        {
            return await _transactionCommandServices.InquiryTransactionStatusAsync(filter);
        }

        [Route("GetFilteredPayaTransactionList")]
        [HttpPost]
        public async Task<ApiResult<List<PayaTransactionDTO>>> GetFilteredPayaTransactionList(PayaTransactionFilter filter)
        {
            return await _payaTransactionServices.GetFilteredPayaTransactionListAsync(filter);
        }

        [Route("GetTransferCardToCardTransaction")]
        [HttpPost]
        public async Task<ApiResult<List<TransferCardDTO>>> GetTransferCardToCardTransaction(TransferCardFilter filter)
        {
            return await _transferCardServices.GetTransferCardToCardTransactionAsync(filter);
        }

        [Route("GetBlockedDepositDetails")]
        [HttpPost]
        public async Task<ApiResult<DepositStateChangesTransactionDTO>> GetBlockDepositDetails(AhkamTransactionFilterModel filter)
        {
            return await _depositStateChangesTransactionServices.GetBlockDepositDetailsAsync(filter);
        }
    }
}
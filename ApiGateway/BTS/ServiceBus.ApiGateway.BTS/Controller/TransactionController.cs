using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions.Commands;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions.DTOs;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions.Filters;

namespace ServiceBus.ApiGateway.BTS.Controller
{
    [Route("BTS/[controller]")]
    [Route("BTM/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        #region properties & constructors
        private readonly ITransactionCommandServices _transactionCommandServices;
        private readonly ITransactionQueryServices _transactionQueryServices;

        private readonly IEdghamTransactionQueryServices _edghamTransactionServices;

        public TransactionController(
            ITransactionCommandServices transactionCommandServices,
            IEdghamTransactionQueryServices edghamTransactionServices,
            ITransactionQueryServices transactionQueryServices)
        {
            _transactionCommandServices = transactionCommandServices;
            _edghamTransactionServices = edghamTransactionServices;
            _transactionQueryServices = transactionQueryServices;
        }
        #endregion

        [Route("GetOrInsertVer01")]
        [HttpPost]
        public async Task<ApiResult<GetOrInserResultDTO>> GetOrInsertVer01(InsertOrUpdateTransaction model)
        {
            return await _transactionCommandServices.GetOrInsertVer01(model);
        }

        [Route("GetOrInsertVer02")]
        [HttpPost]
        public async Task<ApiResult<GetOrInserResultDTO>> GetOrInsertVer02(InsertOrUpdateTransaction model)
        {
            return await _transactionCommandServices.GetOrInsertVer02(model);
        }

        [Route("CheckExistsById")]
        [HttpPost]
        public async Task<ApiResult<GetOrInserResultDTO>> CheckExistsByTransactionId(TransactionExistenceFilter model)
        {
            return await _transactionQueryServices.CheckExistsByTransactionId(model);
        }

        [Route("GetRequestTransactionId")]
        [HttpPost]
        public async Task<ApiResult<GetRequestTransactionIdDTO>> GetRequestTransactionId(TransactionSmallFilter model)
        {
            return await _transactionQueryServices.GetRequestTransactionId(model);
        }

        [Route("GetEdghamStatus")]
        [HttpPost]
        public async Task<ApiResult<EdghamTransactionStatusDTO>> GetEdghamStatus(TransactionSmallFilter model)
        {
            return await _edghamTransactionServices.GetEdghamStatus(model);
        }


        [Route("GetEdghamTransactionReport")]
        [HttpPost]
        public async Task<ApiResult<IEnumerable<EdghamTransactionPeriodDTO>>> GetEdghamTransactionReport(EdghamTransactionReportFilter model)
        {
            return await _edghamTransactionServices.GetEdghamTransactionReport(model);
        }

        [Route("UpdateState")]
        [HttpPost]
        public async Task<ApiResult<bool>> UpdateState(UpdateTransactionState model)
        {
            return await _transactionCommandServices.UpdateState(model);
        }

        [Route("GeneralReverse")]
        [HttpPost]
        public async Task<ApiResult<IEnumerable<object>>> GeneralReverse(ReverseTransactionCommand command)
        {
            SetHeaders(command);
            return await _transactionCommandServices.Reverse(command);
        }

        private void SetHeaders(ReverseTransactionCommand command)
        {
            if (Request == null || Request.Headers == null)
                return;

            if (Request.Headers.TryGetValue("RequestId", out var allRequestIds))
                command.RequestId = allRequestIds.Last();

            if (Request.Headers.TryGetValue("accessToken", out var tokenHeader))
                command.Token = tokenHeader.FirstOrDefault();
        }
    }
}
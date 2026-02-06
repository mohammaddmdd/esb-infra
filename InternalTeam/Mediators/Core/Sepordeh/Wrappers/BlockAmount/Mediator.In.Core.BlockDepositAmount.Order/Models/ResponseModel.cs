
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.In.Core.BlockDepositAmount.Order.Models
{
    
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public ResultData ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

    }

    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public ResultInnerResult Result { get; set; }
    }
    
    public class ResultInnerResult
    {
        public long? Id { get; set; }

        public string Status { get; set; }

        public string Type { get; set; }

        public decimal? Amount { get; set; }

        public string CreationDate { get; set; }

        public string SrcWallet { get; set; }

        public decimal? UnblockAmount { get; set; }

        public string Context { get; set; }

        public decimal? WillBeBlockAmount { get; set; }

        public string Deadline { get; set; }

        public string CauseType { get; set; }

        public decimal? BranchCode { get; set; }

        public string TransactionId { get; set; }


    }
}

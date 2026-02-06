using System;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Mediator.Shaparak.PayaTransferInquiry.End.Models.SubModels;

namespace Mediator.Shaparak.PayaTransferInquiry.End.Models
{
    internal class BtmPayaInquiryResponse : PayaTransaction
    {
        public string TransactionNumber { get; set; }

        public string TransactionDate { get; set; }

        public string TransactionTime { get; set; }

        public long TransactionDateTime { get; set; }

        public string BankName { get; set; }

        public string State { get; set; }

        public string BranchId { get; set; }        

        public DateTime InsertDate { get; set; }

        public DateTime? BaseDateTime { get; set; }
    }

    public class SearchPayaDetailsResponse
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        public List<SearchPayaDetailResult> ResultData { get; set; }        
    }
}

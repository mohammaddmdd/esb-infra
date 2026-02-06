
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Mediator.Shaparak.PayaTransferInquiry.End.Models.SubModels
{
    public class SearchPayaDetailResult
    {
        public bool IsSuccess { get; set; }
       
        public long RsCode { get; set; }
        
        public string Message { get; set; }

        [JsonProperty("errors")]
        public List<Errors> Errors { get; set; }

        public List<SearchPayaDetailsResultData> ResultData { get; set; }
    }

    public class SearchPayaDetailsResultData
    {
        public string RefrenceNumber { get; set; }
       
        public string ExecutionDate { get; set; }
        
        public string TransactionDateTime { get; set; }
        
        public string Amount { get; set; }
        
        public string BankSwiftCode { get; set; }
        
        public string State { get; set; }
        
        public string BranchCode { get; set; }
        
        public string SourceIban { get; set; }
        
        public string SourceDepositNumber { get; set; }
        
        public string DestinationIban { get; set; }
        
        public string SourceComment { get; set; }
        
        public string AccountName { get; set; }
        
        public string NewFormatState { get; set; }
        
        public string DocumentNumber { get; set; }
        
        public string TransactionNumber { get; set; }
        
        public string DestinationBankCode { get; set; }
        
        public string DestinationBankName { get; set; }

        public string ForeignState { get; set; }
    }

    public class Errors
    {
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
    }
}

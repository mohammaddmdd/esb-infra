using Microsoft.AspNetCore.Server.HttpSys;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Transactions;

namespace Mediator.In.Satna.SearchSatnaDetails.Models
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public List<SatnaResponseModel> ResultData { get; set; }
    }

    public class SatnaResponseModel
    {
        public string TransactionId { get; set; }
        public string LastState { get; set; }
        public string SourceCustomerNumber { get; set; }
        public string SourceFirstName { get; set; }
        public string SourceLastName { get; set; }
        public string amount { get; set; }
        public string DestinationFirstName { get; set; }
        public string DestinationLastName { get; set; }
        public string DestinationBankName { get; set; }
        public string SourceBranchCode { get; set; }
        public string MessageReferenceNumber { get; set; }
        public string TransactionReferenceNumber { get; set; }
        public string CreationDate { get; set; }
        public string CreationTime { get; set; }
        public string UserName { get; set; }
        public string SendDate { get; set; }
        public string SendTime { get; set; }
        public string StatusCode { get; set; }
        public string StatusValue { get; set; }
        public string TransactionChannelType { get; set; }
        public string SourceIban { get; set; }
        public string DueDate { get; set; }
        public string DocumentNumber { get; set; }
        public string TransactionCode { get; set; }
        public string DestinationBicCode { get; set; }
        public string LastStateValue { get; set; }
             
    }
}
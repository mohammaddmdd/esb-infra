using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.In.Satna.SearchSatnaDetails.Aggregator.Models
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public List<ResponseDetails> ResultData { get; set; }
    }

    public class ResponseDetails
    {
        public string SourceReturnDepositNumber { get; set; }
        public string SourceCustomerNumber { get; set; }
        public string SourceName { get; set; }
        public string SourceLastName { get; set; }
        public string Amount { get; set; }
        public string RecieverName { get; set; }
        public string RecieverLastName { get; set; }
        public string DestinationBankName { get; set; }
        public string DestinationBranchName { get; set; }
        public string RecieverDepositNumber { get; set; }
        public string UserReferenceNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public string CreationTime { get; set; }
        public string CreationDate { get; set; }
        public string UserName { get; set; }
        public string SendDate { get; set; }
        public string SendTime { get; set; }
        public string StatusCode { get; set; }
        public string StatusValue { get; set; }
        public string TransactionChannelType { get; set; }
        public string SourceIban { get; set; }
        public string DueDate { get; set; }
        public string DocumentNumber { get; set; }
        public string TransactionNumber { get; set; }
        public string DestinationBankCode { get; set; }
        public string DestinationBankSwiftCode { get; set; }
        public string SenderDepositNumber { get; set; }
    }
}
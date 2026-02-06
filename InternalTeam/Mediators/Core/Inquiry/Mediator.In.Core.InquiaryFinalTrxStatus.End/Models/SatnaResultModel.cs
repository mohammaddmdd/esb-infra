using System.Collections.Generic;

namespace Mediator.In.Core.InquiaryFinalTrxStatus.End.Models
{
    public class SatnaResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public int? Count { get; set; }
        public List<SatnaResult> ResultData { get; set; }
    }

    public class SatnaResult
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

using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.In.Ach.SearchGroupPayaDetails.Aggregator.Models
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<EsbInquiryRegisteredCtResultDataModel> ResultData { get; set; }
    }

    public class EsbInquiryRegisteredCtResultDataModel
    {
        public string EndToEndIdentification { get; set; }
        public string CreateDateTime { get; set; }
        public long? Amount { get; set; }
        public string CreditorIban { get; set; }
        public string DebtorBic { get; set; }
        public string DebtorBranch { get; set; }
        public string State { get; set; }//3
        public string NewFormatState { get; set; }//4
        public string SourceComment { get; set; }
        public string InsertDate { get; set; }
        public string CreditorName { get; set; }
        public string CreditorBic { get; set; }
        public string DocumentNumber { get; set; }
        public string TransactionCode { get; set; }
        public string CreditorBankName { get; set; }
        public string TransactionId { get; set; }
        public string InstructionIdentification { get; set; }
        public string PersianState { get; set; }//PersianState & ACHStateName FROM DC
        public string ForeignState { get; set; }//4
        public string SourceTMBillNumber { get; set; }
        public string DebtorIban { get; set; }
        public string DebtorDepositNumber { get; set; }
        public string RegisterTime { get; set; }
        public string StateName { get; set; }
        public string DestinationBankCode { get; set; }
    }
}
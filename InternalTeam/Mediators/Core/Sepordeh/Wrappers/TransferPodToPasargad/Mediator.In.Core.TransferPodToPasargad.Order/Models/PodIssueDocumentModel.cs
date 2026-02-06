using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.TransferPodToPasargad.Order.Models
{
    internal class PodIssueDocumentRequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Amount { get; set; }
        public string SourceDepositNumber { get; set; }
        public string TraceCode { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)=>3064")]
        public string WorkingDate { get; set; }
        public string MerchantBankId { get; set; }
        public int BranchCode { get; set; }
        public string Terminal { get; set; }
        public string LocalTransactionDate { get; set; }
        public string LocalTransactionTime { get; set; }
        public string CardNumber { get; set; }
        public string Description { get; set; }
        public int TransactionType { get; set; }
        public string DestinationDocumentItemDescription { get; set; }
        public string SourceDocumentItemDescription { get; set; }
        public string DestinationDepositNumber { get; set; }
        public int BankCode { get; set; }
        public string CurrencyCode { get; set; }
        public string TerminalTypeCode { get; set; }
        public string SecondCardInfo { get; set; }
        public string DocumentExtraInfo { get; set; }
        public int SourceTransactionTypeCodes { get; set; }
        public int DestTransactionTypeCodes { get; set; }


        internal static PodIssueDocumentRequestModel Create(InputRequestModel requestModel, TransferTypeMapping transferType, PodIssueDocumentConfig config)
        {
            return new PodIssueDocumentRequestModel()
            {
                TransactionId = requestModel.TransactionId,
                Amount = requestModel.Amount.ToSafeString(),
                SourceDepositNumber = requestModel.SrcAccountNumber,
                //TraceCode = "",
                WorkingDate = requestModel.WorkingDate,
                //MerchantBankId = "",
                //Terminal = "",
                LocalTransactionDate = PersianDateTimeHelper.Now.ToString("yyyy/MM/dd"),
                LocalTransactionTime = PersianDateTimeHelper.Now.ToString("HH:mm:ss"),
                //CardNumber = "",
                SourceTransactionTypeCodes = requestModel.SourceTransactionTypeCodes.ToSafeInt(),
                DestTransactionTypeCodes = requestModel.DestTransactionTypeCodes.ToSafeInt(),
                TransactionType = requestModel.TransactionType.ToSafeInt(),
                DestinationDocumentItemDescription = requestModel.Comment,
                SourceDocumentItemDescription = requestModel.Comment,
                DestinationDepositNumber = config.DestinationDepositNumber,
                Description = requestModel.DocumentTitle,
                //CurrencyCode = "",
                //TerminalTypeCode = "",
                //SecondCardInfo = "",
                DocumentExtraInfo = requestModel.SrcSystemMetaData.ToSafeString(),

            };
        }
    }
}

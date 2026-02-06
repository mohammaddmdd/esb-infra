using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Ach.SearchPayaDetailsFromCore.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string SourceDepositNumberOrIban { get; set; }

        public string TransactionNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string FromDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string ToDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string FromTransactionDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string ToTransactionDate { get; set; }

        public string Status { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string FromAmount { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ToAmount { get; set; }

        public string DestinationIban { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string FirstResult { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string MaxResult { get; set; }

        public string FileUniqueIdentifier { get; set; }

        public string ReceiverFirstName { get; set; }

        public string ReceiverLastName { get; set; }

        public string RecieverFullName { get; set; }

        public string BranchCode { get; set; }

        public string BankerId { get; set; }

        public string Bank { get; set; }

        public string TransactionId { get; set; }

        public string TransferMoneyBillNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm)")]
        public string FromTime { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm)")]
        public string ToTime { get; set; }

        public string AsyncTrackerId { get; set; }
       public bool? InquirayPayaWithTransactionId { get; set; }

        public bool IsRequestOnlyByTransactionId()
        {
            return !string.IsNullOrEmpty(TransactionId) &&
                string.IsNullOrEmpty(SourceDepositNumberOrIban) &&
                string.IsNullOrEmpty(TransactionNumber) &&
                string.IsNullOrEmpty(FromDate) &&
                string.IsNullOrEmpty(ToDate) &&
                string.IsNullOrEmpty(FromTransactionDate) &&
                string.IsNullOrEmpty(ToTransactionDate) &&
                string.IsNullOrEmpty(Status) &&
                string.IsNullOrEmpty(FromAmount) &&
                string.IsNullOrEmpty(ToAmount) &&
                string.IsNullOrEmpty(DestinationIban) &&
                string.IsNullOrEmpty(FirstResult) &&
                string.IsNullOrEmpty(MaxResult) &&
                string.IsNullOrEmpty(FileUniqueIdentifier) &&
                string.IsNullOrEmpty(ReceiverFirstName) &&
                string.IsNullOrEmpty(ReceiverLastName) &&
                string.IsNullOrEmpty(RecieverFullName) &&
                string.IsNullOrEmpty(BranchCode) &&
                string.IsNullOrEmpty(BankerId) &&
                string.IsNullOrEmpty(Bank) &&
                string.IsNullOrEmpty(TransferMoneyBillNumber) &&
                string.IsNullOrEmpty(FromTime) &&
                string.IsNullOrEmpty(ToTime);
        }

        public void Validate()
        {
            var errorList = new List<ErrorItem>();

            if (string.IsNullOrWhiteSpace(TransactionId) && string.IsNullOrWhiteSpace(AsyncTrackerId))
            {
                if (string.IsNullOrEmpty(FirstResult))
                {
                    errorList.Add(new ErrorItem { Code = 3064, ParamName = "FirstResult", ParamPath = "FirstResult" });
                }
                if (string.IsNullOrEmpty(MaxResult))
                {
                    errorList.Add(new ErrorItem { Code = 3064, ParamName = "MaxResult", ParamPath = "MaxResult" });
                }
            }

            if (errorList.Any())
            {
                throw new MediatorException("InFlowException", 1038, errorList);
            }
        }
    }
}
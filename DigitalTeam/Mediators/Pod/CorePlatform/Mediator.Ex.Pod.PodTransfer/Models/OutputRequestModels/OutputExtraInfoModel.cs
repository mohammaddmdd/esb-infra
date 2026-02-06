using Mediator.Ex.Pod.PodTransfer.Models.InputRequestModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Pod.PodTransfer.Models.OutputRequestModels
{
    internal class OutputExtraInfo
    {
        [JsonProperty("SRC_IBAN", NullValueHandling = NullValueHandling.Ignore)]
        public string SourceIban { get; set; }

        [JsonProperty("DEST_IBAN", NullValueHandling = NullValueHandling.Ignore)]
        public string DestinationIban { get; set; }

        [JsonProperty("RECEIVER_FULL_NAME", NullValueHandling = NullValueHandling.Ignore)]
        public string ReceiverFullName { get; set; }

        [JsonProperty("DI_RELATEDBRANCH_CODE", NullValueHandling = NullValueHandling.Ignore)]
        public string DocumentItemRelateBranchCode { get; set; }

        [JsonProperty("DI_RELATEDBRANCH_NAME", NullValueHandling = NullValueHandling.Ignore)]
        public string DocumentItemRelateBranchName { get; set; }

        [JsonProperty("REFERENCE_NUMBER", NullValueHandling = NullValueHandling.Ignore)]
        public string ReferenceNumber { get; set; }

        [JsonProperty("FIRST_NAME", NullValueHandling = NullValueHandling.Ignore)]
        public string FirstName { get; set; }

        [JsonProperty("LAST_NAME", NullValueHandling = NullValueHandling.Ignore)]
        public string LastName { get; set; }

        [JsonProperty("SENDER_FULL_NAME", NullValueHandling = NullValueHandling.Ignore)]
        public string SenderFullName { get; set; }

        [JsonProperty("DETAIL_TYPE_ID", NullValueHandling = NullValueHandling.Ignore)]
        public int? DetailTypeId { get; set; }

        [JsonProperty("DETAIL_TYPE", NullValueHandling = NullValueHandling.Ignore)]
        public string DetailType { get; set; }

        [JsonProperty("TRX_FIRST_NAME", NullValueHandling = NullValueHandling.Ignore)]
        public string SenderFirstName { get; set; }

        [JsonProperty("TRX_LAST_NAME", NullValueHandling = NullValueHandling.Ignore)]
        public string SenderLastName { get; set; }

        [JsonProperty("D_PAYMENTBILLNUMBER", NullValueHandling = NullValueHandling.Ignore)]
        public string PaymentBillNumber { get; set; }

        [JsonProperty("IS_CASH", NullValueHandling = NullValueHandling.Ignore)]
        public int? IsCash { get; set; }

        [JsonProperty("REQUEST_NATIONAL_CODE", NullValueHandling = NullValueHandling.Ignore)]
        public string RequestNationalCode { get; set; }

        [JsonProperty("ITEM_TRX_TYPE", NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionType { get; set; }



        [JsonProperty("SRC_BANK_CODE", NullValueHandling = NullValueHandling.Ignore)]
        public string SourceBankCode { get; set; }


        [JsonProperty("SRC_BANK_NAME", NullValueHandling = NullValueHandling.Ignore)]
        public string SourceBankName { get; set; }


        


        public static OutputExtraInfo Create(InputExtraInfo inputExtraInfo, int? detailTypeId, string detailType)
        {
            if (inputExtraInfo == null)
                return null;
            return new OutputExtraInfo
            {
                SourceIban = inputExtraInfo.SourceIban,
                DestinationIban = inputExtraInfo.DestinationIban,
                ReceiverFullName = inputExtraInfo.ReceiverFullName,
                DocumentItemRelateBranchCode = inputExtraInfo.DocumentItemRelateBranchCode,
                DocumentItemRelateBranchName = inputExtraInfo.DocumentItemRelateBranchName,
                FirstName = inputExtraInfo.FirstName,
                LastName = inputExtraInfo.LastName,
                SenderFullName = inputExtraInfo.SenderFullName,
                DetailTypeId = detailTypeId,
                DetailType = detailType,
                SenderFirstName = inputExtraInfo.SenderFirstName,
                SenderLastName = inputExtraInfo.SenderLastName,
                PaymentBillNumber = inputExtraInfo.PaymentBillNumber,
                IsCash = inputExtraInfo.IsCash,
                RequestNationalCode = inputExtraInfo.RequestNationalCode,
                ReferenceNumber = inputExtraInfo.ReferenceNumber,
                TransactionType = inputExtraInfo.TransactionType,
                SourceBankName= inputExtraInfo.SourceBankName,
                SourceBankCode = inputExtraInfo.SourceBankCode
            };
        }
    }
}
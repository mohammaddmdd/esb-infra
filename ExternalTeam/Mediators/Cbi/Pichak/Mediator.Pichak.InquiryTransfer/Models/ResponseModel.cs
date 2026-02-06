using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Pichak.InquiryTransfer.Models
{
    #region SuccessResponse
    public class SuccessResponse
    {
        [JsonProperty("sayadId")]
        public string SayadId { get; set; }

        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }

        [JsonProperty("bankCode")]
        public string BankCode { get; set; }

        [JsonProperty("amount")]
        public long Amount { get; set; }

        [JsonProperty("dueDate")]
        public string DueDate { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("serialNo")]
        public string SerialNo { get; set; }

        [JsonProperty("seriesNo")]
        public string SeriesNo { get; set; }

        [JsonProperty("fromIban")]
        public string FromIban { get; set; }

        [JsonProperty("giveBack")]
        public string GiveBack { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }

        [JsonProperty("currency")]
        public int Currency { get; set; }

        [JsonProperty("chequeStatus")]
        public int ChequeStatus { get; set; }

        [JsonProperty("chequeType")]
        public int ChequeType { get; set; }

        [JsonProperty("chequeMedia")]
        public int ChequeMedia { get; set; }

        [JsonProperty("blockStatus")]
        public int BlockStatus { get; set; }

        [JsonProperty("guaranteeStatus")]
        public int GuaranteeStatus { get; set; }

        [JsonProperty("locked")]
        public int Locked { get; set; }

        [JsonProperty("holders")]
        public List<ResponseHolder> Holders { get; set; }

        [JsonProperty("receivers")]
        public List<ResponseReceiver> Receivers { get; set; }

        [JsonProperty("curTransferDescription")]
        public string CurTransferDescription { get; set; }

        [JsonProperty("curTransferReason")]
        public string CurTransferReason { get; set; }
    }
    #endregion

    #region FailedResponse
    public class FailedResponseBase
    {
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
    }
    public class FailedResponse : FailedResponseBase
    {

        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }
    public class FailedValidationResponse : FailedResponseBase
    {
        [JsonProperty("errorMessage")]
        public Dictionary<string, string> ErrorMessage { get; set; }
    }
    #endregion
}

using Newtonsoft.Json;
 

namespace Mediator.In.Core.GroupPaymentInquiryFromCore.Models
{
    public class ResponseModel
    {
        private decimal? amount;
        private decimal? totalPayaAmount;
        private decimal? totalSatnaAmount;
        private decimal? totalInternalAmount;
        private decimal? countPaya;
        private decimal? countSatna;
        private decimal? countInternal;
        private decimal? totalPayaCommission;
        private decimal? totalSatnaCommission;
        private decimal? totalInternalCommission;
        private decimal? payaCommission;
        private decimal? satnaCommission;
        private decimal? totalValidCount;
        private decimal? totalValidAmount;


        [JsonProperty("AMOUNT")]
        public decimal? Amount {
            get { return amount; }
            set { amount = value == null ? 0 : value; }
        }
        [JsonProperty("LAST_STATUS")]
        public string TaskItemState { get; set; }
        [JsonProperty("STATUS")]
        public string FinalStatusDesc { get; set; }
        [JsonProperty("STATUS_CODE")]
        public string FinalStatusCode { get; set; }
        [JsonProperty("PAYMENT_TYPE")]
        public string TransactionType { get; set; }
        [JsonProperty("CREATE_DATE")]
        public string TransactionDate { get; set; }
        [JsonProperty("DESCRIPTION")]
        public string TransactionDescription { get; set; }
        [JsonProperty("TRANSACTION_NUMBER")]
        public string RefrenceNumber { get; set; }
        [JsonProperty("BRANCH_CODE")]
        public string BranchCode { get; set; }
        [JsonProperty("DOCUMENT_NUMBER")]
        public string DocumentNumber { get; set; }
        [JsonProperty("BANK_CODE")]
        public string DestinationBankCode { get; set; }
        [JsonProperty("BANK_NAME")]
        public string DestinationBankName { get; set; }
        [JsonProperty("SATNA_COMMISSION")]
        public decimal? SatnaCommission
        {
            get { return satnaCommission; }
            set { satnaCommission = value == null ? 0 : value; }
        }
        [JsonProperty("PAYA_COMMISSION")]
        public decimal? PayaCommission
        {
            get { return payaCommission; }
            set { payaCommission = value == null ? 0 : value; }
        }

        [JsonProperty("DEST_IBAN")]
        public string DestinationIban { get; set; }

        [JsonProperty("END_TO_END_ID")]
        public string EndToEndId { get; set; }

        [JsonProperty("REFERENCE_NUMBER")]
        public string   ReferenceNumber { get; set; }

        [JsonProperty("USER_REFERENCE_NUMBER")]
        public string UserReferenceNumber { get; set; }

        [JsonProperty("totalPayaCommission")]
        public decimal? TotalPayaCommission
        {
            get { return totalPayaCommission; }
            set { totalPayaCommission = value == null ? 0 : value; }
        }
        [JsonProperty("totalSatnaCommission")]
        public decimal? TotalSatnaCommission
        {
            get { return totalSatnaCommission; }
            set { totalSatnaCommission = value == null ? 0 : value; }
        }
        [JsonProperty("totalInternalCommission")]
        public decimal? TotalInternalCommission
        {
            get { return totalInternalCommission; }
            set { totalInternalCommission = value == null ? 0 : value; }
        }

        [JsonProperty("totalSatnaAmount")]
        public decimal? TotalSatnaAmount
        {
            get { return totalSatnaAmount; }
            set { totalSatnaAmount = value == null ? 0 : value; }
        }
        [JsonProperty("totalPayaAmount")]
        public decimal? TotalPayaAmount
        {
            get { return totalPayaAmount; }
            set { totalPayaAmount = value == null ? 0 : value; }
        }
        [JsonProperty("totalInternalAmount")]
        public decimal? TotalInternalAmount
        {
            get { return totalInternalAmount; }
            set { totalInternalAmount = value == null ? 0 : value; }
        }
        [JsonProperty("countPaya")]
        public decimal? CountPaya
        {
            get { return countPaya; }
            set { countPaya = value == null ? 0 : value; }
        }
        [JsonProperty("countSatna")]
        public decimal? CountSatna
        {
            get { return countSatna; }
            set { countSatna = value == null ? 0 : value; }
        }
        [JsonProperty("countInternal")]
        public decimal? CountInternal
        {
            get { return countInternal; }
            set { countInternal = value == null ? 0 : value; }
        }
        [JsonProperty("error_desc")]
        public string ErrorDesc { get; set; }
        [JsonProperty("error_description")]
        public string Error_Description { get; set; }
        [JsonProperty("TotalUnSuccessPayaAmount")]
        public decimal? TotalUnSuccessPayaAmount { get; set; }
        [JsonProperty("TotalUnSuccessSatnaAmount")]
        public decimal? TotalUnSuccessSatnaAmount { get; set; }
        [JsonProperty("TotalUnSuccessInternalAmount")]
        public decimal? TotalUnSuccessInternalAmount { get; set; }
        [JsonProperty("TotalWaitingAmount")]
        public decimal? TotalWaitingAmount { get; set; }
        [JsonProperty("TotalWaitingCount")]
        public decimal? TotalWaitingCount { get; set; }
        [JsonProperty("TotalValidCount")]
        public decimal? TotalValidCount
        {
            get { return totalValidCount; }
            set { totalValidCount = value == null ? 0 : value; }
        }
        [JsonProperty("TotalValidAmount")]
        public decimal? TotalValidAmount
        {
            get { return totalValidAmount; }
            set { totalValidAmount = value == null ? 0 : value; }
        }
        [JsonProperty("ROWNUMBER")]
        public string LineNumber { get; set; }

    }
    public class EsbTransactionInfo
    {
         
        [JsonProperty("LineCount")]
        public string LineCount { get; set; }

        [JsonProperty("ErrorCount")]
        public string ErrorCount { get; set; }
        [JsonProperty("TotalAmount")]
        public string TotalAmount { get; set; }

        [JsonProperty("RecordErrorsList")]
        public string RecordErrorsList { get; set; }
        
    }
}

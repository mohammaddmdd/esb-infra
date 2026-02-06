using Newtonsoft.Json;

namespace Mediator.In.Ach.TransferPayaFromBranch.Models
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public CTRecordModel CTRecordModel { get; set; }
    }

    public class CTRecordModel
    {
        [JsonProperty("ID")]
        public long Id { get; set; }

        [JsonProperty("TRANSACTION_ID")]
        public string TransactionId { get; set; }

        [JsonProperty("INSTRUCTION_IDENTIFICATION")]
        public string InstructionIdentification { get; set; }

        [JsonProperty("ENDTOEND_IDENTIFICATION")]
        public string EndToEndIdentification { get; set; }

        [JsonProperty("CCY")]
        public string Ccy { get; set; }

        [JsonProperty("AMOUNT")]
        public decimal? Amount { get; set; }

        [JsonProperty("FEE_AMOUNT")]
        public decimal? FeeAmount { get; set; }

        [JsonProperty("CHARGE_BEARER")]
        public string ChargeBearer { get; set; }

        [JsonProperty("DEBTOR_NAME")]
        public string DebtorName { get; set; }

        [JsonProperty("DEBTOR_ADDRESS_LINE")]
        public string DebtorAddressLine { get; set; }

        [JsonProperty("DEBTOR_COUNTRY")]
        public string DebtorCountry { get; set; }

        /// <summary>
        /// DebtorNationalCode + DebtorShahabCode
        /// </summary>
        //[JsonProperty("DEBTOR_IDENTIFICATION")]
        //public string DebtorIdentification { get; set; }

        /// <summary>
        /// DebtorBranchCode + DebtorTransactionChannel + IsGroupCt
        /// </summary>
        //[JsonProperty("DEBTOR_ID_TYPE")]
        //public string DebtorIdType { get; set; }

        [JsonProperty("DEBTOR_IBAN")]
        public string DebtorIban { get; set; }

        [JsonProperty("DEBTOR_BIC")]
        public string DebtorBic { get; set; }

        [JsonProperty("CREDITOR_BIC")]
        public string CreditorBic { get; set; }

        [JsonProperty("CREDITOR_NAME")]
        public string CreditorName { get; set; }

        [JsonProperty("CREDITOR_ADDRESS_LINE")]
        public string CreditorAddressLine { get; set; }

        [JsonProperty("CREDITOR_COUNTRY")]
        public string CreditorCountry { get; set; }

        [JsonProperty("TRANSACTION_IDENTIFICATION")]
        public string TransactionIdentification { get; set; }
        /// <summary>
        /// CreditorNationalCode + CreditorShahabCode
        /// </summary>
        //[JsonProperty("CREDITOR_IDENTIFICATION")]
        //public string CreditorIdentification { get; set; }

        /// <summary>
        /// /// CreditorBranchCode + CreditorTransactionChannel + IsGroupCt
        /// </summary>
        //[JsonProperty("Creditor_Id_Type")]
        //public string CreditorIdType { get; set; }

        [JsonProperty("CREDITOR_IBAN")]
        public string CreditorIban { get; set; }

        //[JsonProperty("REMITTANCE_INFORMATION ")]
        //public string RemittanceInformation { get; set; }|

        [JsonProperty("INSTRUCTING_AGENT_BIC")]
        public string InstructingAgentBic { get; set; }

        [JsonProperty("INSTRUCTED_AGENT_BIC")]
        public string InstructedAgentBic { get; set; }

        [JsonProperty("PAYMENT_TYPE_SERVICE_LEVEL")]
        public string PaymentTypeServiceLevel { get; set; }

        [JsonProperty("INSERT_DATE")]
        public DateTime InsertDate { get; set; }

        [JsonProperty("DESCRIPTION")]
        public string Description { get; set; }

        [JsonProperty("SOURCE_COMMENT")]
        public string SourceComment { get; set; }

        [JsonProperty("DETAIL_TYPE")]
        public string DetailType { get; set; }

        [JsonProperty("IS_AUTO_VERIFY")]
        public bool IsAutoVerify { get; set; }

        [JsonProperty("DESTINATION_COMMENT")]
        public string DestinationComment { get; set; }

        [JsonProperty("DEBTOR_NATIONAL_CODE")]
        public string DebtorNationalCode { get; set; }

        [JsonProperty("PHONE_NUMBER")]
        public string PhoneNumber { get; set; }

        [JsonProperty("MOBILE_NUMBER")]
        public string MobileNumber { get; set; }

        [JsonProperty("RETURN_DEPOSIT_NUMBER")]
        public string ReturnDepositNumber { get; set; }

        [JsonProperty("COMMISSION_DEPOSIT_NUMBER")]
        public string CommissionDepositNumber { get; set; }

        [JsonProperty("DEBTOR_TRANSACTION_CHANNEL")]
        public string DebtorTransactionChannel { get; set; }//ENUM

        [JsonProperty("ACCESS_TOKEN")]
        public string AccessToken { get; set; }

        [JsonProperty("DEBTOR_SHAHAB_CODE")]
        public string DebtorShahabCode { get; set; }

        [JsonProperty("SENT_TO_CENTRALBANK_IBAN")]
        public string SentToCentralBankIban { get; set; }

        [JsonProperty("REVERSIBLE")]
        public bool Reversible { get; set; }

        [JsonProperty("SOURCE_TM_BILL_NUMBER")]
        public string SourceTMBillNumber { get; set; }

        [JsonProperty("ASYNC_TRACKER_ID")]
        public string AsyncTrackerId { get; set; }

        [JsonProperty("IS_FROM_BOX")]
        public bool IsFromBox { get; set; }

        [JsonProperty("IS_GROUP_CT")]
        public int IsGroupCt { get; set; }

        [JsonProperty("DEBTOR_BRANCH_CODE")]
        public string DebtorBranchCode { get; set; }

        [JsonProperty("BRANCH_CODE")]
        public string BranchCode { get; set; }

        [JsonProperty("DUE_DATE")]
        public DateTime DueDate { get; set; }

        [JsonProperty("DEBTOR_BANK_NAME")]
        public string DebtorBankName { get; set; }

        [JsonProperty("CREDITOR_NATIONAL_CODE")]
        public string CreditorNationalCode { get; set; }

        [JsonProperty("CREDITOR_SHAHAB_CODE")]
        public string CreditorShahabCode { get; set; }

        [JsonProperty("CREDITOR_BRANCH_CODE")]
        public string CreditorBranchCode { get; set; }

        [JsonProperty("TRANSFER_KIND")]
        public int TransferKind { get; set; }

        [JsonProperty("TRANSFER_KIND_TEXT")]
        public string TransferKindText { get; set; }

        [JsonProperty("DEBTOR_CHEQUE_NUMBER")]
        public string DebtorChequeNumber { get; set; }

        [JsonProperty("DEBTOR_CUSTOMER_NUMBER")]
        public string DebtorCustomerNumber { get; set; }

        [JsonProperty("DEBTOR_ADDRESS")]
        public string DebtorAddress { get; set; }

        [JsonProperty("DEBTOR_EMAIL")]
        public string DebtorEmail { get; set; }

        [JsonProperty("DEBTOR_DEPOSIT_NUMBER")]
        public string DebtorDepositNumber { get; set; }

        [JsonProperty("API_KEY")]
        public string ApiKey { get; set; }

        [JsonProperty("IP")]
        public string IP { get; set; }

        [JsonProperty("DESTINATION_BANK_CODE")]
        public string DestinationBankCode { get; set; }

        [JsonProperty("DEBTOR_PERSONNEL_CODE")]
        public string DebtorPersonnelCode { get; set; }

        [JsonProperty("USER_NAME")]
        public string Username { get; set; }

        [JsonProperty("ITEM_USER_META_DATA")]
        public List<ExtraDetail> ItemUserMetaData { get; set; }

        [JsonProperty("SYSTEM_META_DATA")]
        public List<ExtraDetail> SystemMetaData { get; set; }

        [JsonProperty("TRANSACTION_TYPE")]
        public string TransactionType { get; set; }

        [JsonProperty("CHEQUE")]
        public Cheque Cheque { get; set; }

        [JsonProperty("BRANCH_REFERENCE_ID")]
        public string BranchReferenceId { get; set; }

        [JsonProperty("DISCOUNT_PERCENT")]
        public int? DiscountPercent { get; set; }

        [JsonProperty("DEBTOR_DEPOSIT_NAME")]
        public string DebtorDepositName { get; set; }
    }

    public class ExtraDetail
    {
        [JsonProperty("KEY")]
        public string Key { get; set; }

        [JsonProperty("VALUE")]
        public string Value { get; set; }
    }

    public class Cheque
    {
        [JsonProperty("SAYAD_ID")]
        public string SayadId { get; set; }

        [JsonProperty("HOLDER_IBAN")]
        public string HolderIban { get; set; }

        [JsonProperty("DEPOSIT_NUMBER")]
        public string DepositNumber { get; set; }

        [JsonProperty("DUE_DATE")]
        public string DueDate { get; set; }

        [JsonProperty("AMOUNT")]
        public decimal? Amount { get; set; }

        [JsonProperty("SIGN_ID")]
        public List<string> SignId { get; set; }

        [JsonProperty("HOLDER_CUSTOMER")]
        public List<ChequeCustomer> HolderCustomer { get; set; }

        [JsonProperty("CARRIER_CHEQUE")]
        public ChequeCustomer CarrierCheque { get; set; }

        [JsonProperty("SYSTEM_META_DATA")]
        public List<ExtraDetail> SystemMetaData { get; set; }
    }

    public class ChequeCustomer
    {
        [JsonProperty("NATIONAL_CODE")]
        public string NationalCode { get; set; }

        [JsonProperty("SHAHAB_CODE")]
        public string ShahabCode { get; set; }

        [JsonProperty("CUSTOMER_TYPE")]
        public string CustomerType { get; set; }
    }
}

using Newtonsoft.Json;

namespace Mediator.In.Bi.ViewDepositTransaction.Models
{
    public class Response
    {
        public string Count { get; set; }
        public string DepositNumber { get; set; }
        public string DepositNumber2 { get; set; }
        public string Number { get; set; }
        public string Title { get; set; }
        public string DepositTypeKind { get; set; }
        public bool? IsSpecial { get; set; }
        public bool? WithdrawRight { get; set; }
        public bool? DepositRight { get; set; }
        public bool? HasSupporter { get; set; }
        public bool? CanOverWithdraw { get; set; }
        public bool? CanOpenDeposit { get; set; }
        public bool? IsExternal { get; set; }
        public string ParentNumber { get; set; }
        public string CurrentAmount { get; set; }
        public string CurrentWithdrawableAmount { get; set; }
        public string CurrencyName { get; set; }
        public string CurrencyISOCode { get; set; }
        public string CurrencySwiftCode { get; set; }
        public string UserName { get; set; }
        public string DebtorAmount { get; set; }
        public string BranchCode { get; set; }
        public string MachineIP { get; set; }
        public string Amount { get; set; }
        public string DocNumber { get; set; }
        public string TransactionAmount { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string Description { get; set; }
        public string UserCode { get; set; }
        public string CurrencyName2 { get; set; }
        public string TransactionCode { get; set; }
        public string TypeTrx { get; set; }
        public string CreditorAmount { get; set; }
        public string TransferMoneyBillNumber { get; set; }
        public string ItemType { get; set; }
        public string ItemScope { get; set; }
        public string ItemUserMetaData { get; set; }
        public string UniqueField { get; set; }
        public string Type { get; set; }
        public string Scope { get; set; }
        public string InitDocumentNumber { get; set; }
        public string ChequeNumbers { get; set; }
        public string UserMetaData { get; set; }
        public string ItemSystemMetaData { get; set; }
        public string SystemMetaData { get; set; }
        public string SequenceCounter { get; set; }
        public string BankName { get; set; }
        public string TransactionSideDestDepositNum { get; set; }
        public string SideAccountNumber { get; set; }
        public string AcquireName { get; set; }
        public string TransactionSideFirstName { get; set; }
        public string GateType { get; set; }
        public string SideImd { get; set; }
        public string BankCode { get; set; }
        public string AcquirerImd { get; set; }
        public string DestCardNumber { get; set; }
        public string SideName { get; set; }
        public string DestDepositNumber { get; set; }
        public string TransactionSideSrcDepositNum { get; set; }
        public string RRN { get; set; }
        public string TransactionSideLastName { get; set; }
        public string AcquireCode { get; set; }
        public string TransactionChannel { get; set; }
        public string TerminalCode { get; set; }
        public string SrcCardNumber { get; set; }
        public string SecondaryBillSerialNumber { get; set; }
        public string SOURCE_OF_ACCOUNT_LOAD_BALANCE_TARGET { get; set; }
        
        public string Tool { get; set; }
        
        public string ChequeNumber { get; set; }
        
        public string SrcIban { get; set; }
        
        public string DestIban { get; set; }
        
        public string SmsDepositNumber { get; set; }
        
        public string SmsDepositId { get; set; }
        
        public string SmsDepositCustomersId { get; set; }
        
        public string SmsDepositTypeHasSupporter { get; set; }
        
        public string TransactionFirstName { get; set; }
        
        public string TransactionLastName { get; set; }
        
        public string TerminalNumber { get; set; }
        
        public string PspCompanyName { get; set; }
        
        public string BankbookCode { get; set; }
        
        public string UpdateLastTransactionDate { get; set; }
        
        public string SrcDepositNumber { get; set; }
        
        public string SupporterInfo { get; set; }
        
        public string AcquireBankCode { get; set; }
        
        public string GateSequence { get; set; }
        
        public string OptionalDescription { get; set; }
        
        public string AcquireBankId { get; set; }
        
        public string AcquireBankName { get; set; }
        
        public string PursuitNumber { get; set; }
        
        public string AccountNumber { get; set; }
        
        public string OperatorCode { get; set; }
        
        public string CoreDate { get; set; }
        
        public string DOCUMENT_ITEM_EXTRA_INFO_OWNER_TYPE_NOTINO { get; set; }
        
        public string DOCUMENT_ITEM_EXTRA_INFO_EVENT_TYPE_NOTINO { get; set; }
        
        public string DOCUMENT_ITEM_EXTRA_INFO_SPECIAL_COMMENT { get; set; }
        
        public string DOCUMENT_ITEM_EXTRA_INFO_SKIP_DEPOSIT_TYPE_BEHAVIOR_DEBTOR_CREDITOR_VALIDATION { get; set; }
        
        public string DOCUMENT_ITEM_EXTRA_INFO_IGNORE_STAGNANT_STATE { get; set; }
        
        public string DOCUMENT_ITEM_EXTRA_INFO_AUTO_INTEREST_DEPOSIT { get; set; }
        
        public string DOCUMENT_ITEM_EXTRA_INFO_GROUP_PAYMENT_SMS_DESCRIPTION { get; set; }
        
        public string DOCUMENT_ITEM_EXTRA_INFO_DEPOSIT_ONACCOUNT_INTEREST_CONTRADICTION_REMOVAL { get; set; }

        public string BillSerial { get; set; }

        public string ShaparakReference { get; set; }
    }

    public class ResponseModel
    {
        [JsonProperty("Report")]
        public List<Response> Report { get; set; }
    }
}

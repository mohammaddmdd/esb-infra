using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.ComponentModel;

namespace Mediator.In.Bi.ViewDepositTransaction.Models
{

    public class ResultDataModel  
    {
        public DepositInfo DepositInfo { get; set; }
        public List<Statement> Statements { get; set; }


        public static List<ResultDataModel> Create(ResponseModel response)
        {
            if (response == null ||!response.Report.AnyNotNull())
            {
                return null;
            }
            var firstRecord = response.Report.First();
            var ResultDataModelRecord = new ResultDataModel
            {
                DepositInfo = new DepositInfo
                {
                    Count = firstRecord.Count,
                    DepositNumber = firstRecord.DepositNumber,
                    Number = firstRecord.Number,
                    Title = firstRecord.Title,
                    DepositTypeKind = firstRecord.DepositTypeKind,
                    IsSpecial = firstRecord.IsSpecial,
                    WithdrawRight = firstRecord.WithdrawRight,
                    DepositRight = firstRecord.DepositRight,
                    HasSupporter = firstRecord.HasSupporter,
                    CanOverWithdraw = firstRecord.CanOverWithdraw,
                    CanOpenDeposit = firstRecord.CanOpenDeposit,
                    IsExternal = firstRecord.IsExternal,
                    ParentNumber = firstRecord.ParentNumber,
                    CurrentAmount = firstRecord.CurrentAmount,
                    CurrentWithdrawableAmount = firstRecord.CurrentWithdrawableAmount,
                    CurrencyName = firstRecord.CurrencyName,
                    CurrencySwiftCode = firstRecord.CurrencySwiftCode,
                    CurrencyISOCode = firstRecord.CurrencyISOCode,

                },
                Statements = response.Report.Select(d => new Statement
                {
                    UserName = d.UserName,
                    DebtorAmount = d.DebtorAmount,
                    CreditorAmount = d.CreditorAmount,
                    BranchCode = d.BranchCode,
                    MachineIP = d.MachineIP,
                    DepositNumber = d.DepositNumber2,
                    Amount = d.Amount,
                    DocNumber = d.DocNumber,
                    TransactionAmount = d.TransactionAmount,
                    Date = d.Date,
                    Time = d.Time,
                    Description = d.Description,
                    UserCode = d.UserCode,
                    CurrencyName = d.CurrencyName2,
                    TransactionCode = d.TransactionCode,
                    TypeTrx = d.TypeTrx,
                    TransferMoneyBillNumber = d.TransferMoneyBillNumber,
                    Type = d.Type,
                    Scope = d.Scope,
                    ItemType = d.ItemType,
                    ItemScope = d.ItemScope,
                    SecondaryBillSerialNumber = d.SecondaryBillSerialNumber,
                    UniqueField = d.UniqueField,
                    InitDocumentNumber = d.InitDocumentNumber,
                    ChequeNumbers = d.ChequeNumbers,
                    ItemUserMetaData = d.ItemUserMetaData,
                    UserMetaData = d.UserMetaData,
                    ItemSystemMetaData = d.ItemSystemMetaData,
                    SystemMetaData = d.SystemMetaData,
                    SequenceCounter = d.SequenceCounter,
                    BankName = d.BankName,
                    TransactionSideDestDepositNum = d.TransactionSideDestDepositNum,
                    SideAccountNumber = d.SideAccountNumber,
                    AcquireName = d.AcquireName,
                    TransactionSideFirstName = d.TransactionSideFirstName,
                    GateType = d.GateType,
                    SideImd = d.SideImd,
                    BankCode = d.BankCode,
                    AcquirerImd = d.AcquirerImd,
                    DestCardNumber = d.DestCardNumber,
                    SideName = d.SideName,
                    DestDepositNumber = d.DestDepositNumber,
                    TransactionSideSrcDepositNum = d.TransactionSideSrcDepositNum,
                    RRN = d.RRN,
                    TransactionSideLastName = d.TransactionSideLastName,
                    AcquireCode = d.AcquireCode,
                    TransactionChannel = d.TransactionChannel,
                    TerminalCode = d.TerminalCode,
                    SrcCardNumber = d.SrcCardNumber,
                    AccountNumber = d.AccountNumber,
                    AcquireBankCode = d.AcquireBankCode,
                    AcquireBankId = d.AcquireBankId,
                    AcquireBankName = d.AcquireBankName,
                    BankbookCode = d.BankbookCode,
                    ChequeNumber = d.ChequeNumber,
                    CoreDate = d.CoreDate,
                    DestIban = d.DestIban,
                    DOCUMENT_ITEM_EXTRA_INFO_AUTO_INTEREST_DEPOSIT = d.DOCUMENT_ITEM_EXTRA_INFO_AUTO_INTEREST_DEPOSIT,
                    DOCUMENT_ITEM_EXTRA_INFO_DEPOSIT_ONACCOUNT_INTEREST_CONTRADICTION_REMOVAL = d.DOCUMENT_ITEM_EXTRA_INFO_DEPOSIT_ONACCOUNT_INTEREST_CONTRADICTION_REMOVAL,
                    DOCUMENT_ITEM_EXTRA_INFO_EVENT_TYPE_NOTINO = d.DOCUMENT_ITEM_EXTRA_INFO_EVENT_TYPE_NOTINO,
                    DOCUMENT_ITEM_EXTRA_INFO_GROUP_PAYMENT_SMS_DESCRIPTION = d.DOCUMENT_ITEM_EXTRA_INFO_GROUP_PAYMENT_SMS_DESCRIPTION,
                    DOCUMENT_ITEM_EXTRA_INFO_IGNORE_STAGNANT_STATE = d.DOCUMENT_ITEM_EXTRA_INFO_IGNORE_STAGNANT_STATE,
                    DOCUMENT_ITEM_EXTRA_INFO_OWNER_TYPE_NOTINO = d.DOCUMENT_ITEM_EXTRA_INFO_OWNER_TYPE_NOTINO,
                    DOCUMENT_ITEM_EXTRA_INFO_SKIP_DEPOSIT_TYPE_BEHAVIOR_DEBTOR_CREDITOR_VALIDATION = d.DOCUMENT_ITEM_EXTRA_INFO_SKIP_DEPOSIT_TYPE_BEHAVIOR_DEBTOR_CREDITOR_VALIDATION,
                    DOCUMENT_ITEM_EXTRA_INFO_SPECIAL_COMMENT = d.DOCUMENT_ITEM_EXTRA_INFO_SPECIAL_COMMENT,
                    GateSequence = d.GateSequence,
                    OperatorCode = d.OperatorCode,
                    OptionalDescription = d.OptionalDescription,
                    PspCompanyName = d.PspCompanyName,
                    PursuitNumber = d.PursuitNumber,
                    SmsDepositCustomersId = d.SmsDepositCustomersId,
                    SmsDepositId = d.SmsDepositId,
                    SmsDepositNumber = d.SmsDepositNumber,
                    SmsDepositTypeHasSupporter = d.SmsDepositTypeHasSupporter,
                    SOURCE_OF_ACCOUNT_LOAD_BALANCE_TARGET = d.SOURCE_OF_ACCOUNT_LOAD_BALANCE_TARGET,
                    SrcDepositNumber = d.SrcDepositNumber,
                    SrcIban = d.SrcIban,
                    SupporterInfo = d.SupporterInfo,
                    TerminalNumber = d.TerminalNumber,
                    Tool = d.Tool,
                    TransactionFirstName = d.TransactionFirstName,
                    TransactionLastName = d.TransactionLastName,
                    UpdateLastTransactionDate = d.UpdateLastTransactionDate,
                    ShaparakReference = d.ShaparakReference
                }).ToList()
            };
            return new List<ResultDataModel>() { ResultDataModelRecord };
        }
    }

    public class DepositInfo
    {
        public string Count { get; set; }
        public string DepositNumber { get; set; }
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

    }

    public class Statement
    {
        public string UserName { get; set; }
        public string DebtorAmount { get; set; }
        public string BranchCode { get; set; }
        public string MachineIP { get; set; }
        public string DepositNumber { get; set; }
        public string Amount { get; set; }
        public string DocNumber { get; set; }
        public string TransactionAmount { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string Description { get; set; }
        public string UserCode { get; set; }
        public string CurrencyName { get; set; }
        public string TransactionCode { get; set; }
        public string TypeTrx { get; set; }
        public string CreditorAmount { get; set; }
        public string TransferMoneyBillNumber { get; set; }
        
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public String Type { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public String Scope { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public String ItemType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public String ItemScope { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public String InitDocumentNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public String ChequeNumbers { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string ItemUserMetaData { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string UserMetaData { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string ItemSystemMetaData { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SystemMetaData { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SequenceCounter { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string BankName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string TransactionSideDestDepositNum { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SideAccountNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string AcquireName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string TransactionSideFirstName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string GateType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SideImd { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string BankCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string AcquirerImd { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string DestCardNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SideName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string DestDepositNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string TransactionSideSrcDepositNum { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string RRN { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string TransactionSideLastName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string AcquireCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string TransactionChannel { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string TerminalCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SrcCardNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SecondaryBillSerialNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string UniqueField { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SOURCE_OF_ACCOUNT_LOAD_BALANCE_TARGET { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string Tool { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string ChequeNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SrcIban { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string DestIban { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SmsDepositNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SmsDepositId { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SmsDepositCustomersId { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SmsDepositTypeHasSupporter { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string TransactionFirstName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string TransactionLastName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string TerminalNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string PspCompanyName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string BankbookCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string UpdateLastTransactionDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SrcDepositNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SupporterInfo { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string AcquireBankCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string GateSequence { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string OptionalDescription { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string AcquireBankId { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string AcquireBankName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string PursuitNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string AccountNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string OperatorCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string CoreDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string DOCUMENT_ITEM_EXTRA_INFO_OWNER_TYPE_NOTINO { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string DOCUMENT_ITEM_EXTRA_INFO_EVENT_TYPE_NOTINO { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string DOCUMENT_ITEM_EXTRA_INFO_SPECIAL_COMMENT { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string DOCUMENT_ITEM_EXTRA_INFO_SKIP_DEPOSIT_TYPE_BEHAVIOR_DEBTOR_CREDITOR_VALIDATION { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string DOCUMENT_ITEM_EXTRA_INFO_IGNORE_STAGNANT_STATE { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string DOCUMENT_ITEM_EXTRA_INFO_AUTO_INTEREST_DEPOSIT { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string DOCUMENT_ITEM_EXTRA_INFO_GROUP_PAYMENT_SMS_DESCRIPTION { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore , DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string DOCUMENT_ITEM_EXTRA_INFO_DEPOSIT_ONACCOUNT_INTEREST_CONTRADICTION_REMOVAL { get; set; }
        public string ShaparakReference { get; set; }
    }


    public class ResultDataModelV2  
    {
        public DepositInfo DepositInfo { get; set; }
        public List<StatementV2> Statements { get; set; }

        public static List<ResultDataModelV2> Create(ResponseModel response)
        {
            if (response == null || !response.Report.AnyNotNull())
            {
                return null;
            }
            var firstRecord = response.Report.First();
            var ResultDataModelRecord = new ResultDataModelV2
            {
                DepositInfo = new DepositInfo
                {
                    Count = firstRecord.Count,
                    DepositNumber = firstRecord.DepositNumber,
                    Number = firstRecord.Number,
                    Title = firstRecord.Title,
                    DepositTypeKind = firstRecord.DepositTypeKind,
                    IsSpecial = firstRecord.IsSpecial,
                    WithdrawRight = firstRecord.WithdrawRight,
                    DepositRight = firstRecord.DepositRight,
                    HasSupporter = firstRecord.HasSupporter,
                    CanOverWithdraw = firstRecord.CanOverWithdraw,
                    CanOpenDeposit = firstRecord.CanOpenDeposit,
                    IsExternal = firstRecord.IsExternal,
                    ParentNumber = firstRecord.ParentNumber,
                    CurrentAmount = firstRecord.CurrentAmount,
                    CurrentWithdrawableAmount = firstRecord.CurrentWithdrawableAmount,
                    CurrencyName = firstRecord.CurrencyName,
                    CurrencySwiftCode = firstRecord.CurrencySwiftCode,
                    CurrencyISOCode = firstRecord.CurrencyISOCode,

                },
                Statements = response.Report.Select(d => new StatementV2
                {
                    UserName = d.UserName,
                    DebtorAmount = d.DebtorAmount,
                    CreditorAmount = d.CreditorAmount,
                    BranchCode = d.BranchCode,
                    MachineIP = d.MachineIP,
                    DepositNumber = d.DepositNumber2,
                    Amount = d.Amount,
                    DocNumber = d.DocNumber,
                    TransactionAmount = d.TransactionAmount,
                    Date = d.Date,
                    Time = d.Time,
                    Description = d.Description,
                    UserCode = d.UserCode,
                    CurrencyName = d.CurrencyName2,
                    TransactionCode = d.TransactionCode,
                    TypeTrx = d.TypeTrx,
                    TransferMoneyBillNumber = d.TransferMoneyBillNumber,
                    Type = d.Type,
                    Scope = d.Scope,
                    ItemType = d.ItemType,
                    ItemScope = d.ItemScope,
                    SecondaryBillSerialNumber = d.SecondaryBillSerialNumber,
                    UniqueField = d.UniqueField,
                    InitDocumentNumber = d.InitDocumentNumber,
                    ChequeNumbers = d.ChequeNumbers,
                    ItemUserMetaData = d.ItemUserMetaData,
                    UserMetaData = d.UserMetaData,
                    ItemSystemMetaData = d.ItemSystemMetaData,
                    SystemMetaData = d.SystemMetaData,
                    SequenceCounter = d.SequenceCounter,
                    BankName = d.BankName,
                    TransactionSideDestDepositNum = d.TransactionSideDestDepositNum,
                    SideAccountNumber = d.SideAccountNumber,
                    AcquireName = d.AcquireName,
                    TransactionSideFirstName = d.TransactionSideFirstName,
                    GateType = d.GateType,
                    SideImd = d.SideImd,
                    BankCode = d.BankCode,
                    AcquirerImd = d.AcquirerImd,
                    DestCardNumber = d.DestCardNumber,
                    SideName = d.SideName,
                    DestDepositNumber = d.DestDepositNumber,
                    TransactionSideSrcDepositNum = d.TransactionSideSrcDepositNum,
                    RRN = d.RRN,
                    TransactionSideLastName = d.TransactionSideLastName,
                    AcquireCode = d.AcquireCode,
                    TransactionChannel = d.TransactionChannel,
                    TerminalCode = d.TerminalCode,
                    SrcCardNumber = d.SrcCardNumber,
                    AccountNumber = d.AccountNumber,
                    AcquireBankCode = d.AcquireBankCode,
                    AcquireBankId = d.AcquireBankId,
                    AcquireBankName = d.AcquireBankName,
                    BankbookCode = d.BankbookCode,
                    ChequeNumber = d.ChequeNumber,
                    CoreDate = d.CoreDate,
                    DestIban = d.DestIban,
                    DOCUMENT_ITEM_EXTRA_INFO_AUTO_INTEREST_DEPOSIT = d.DOCUMENT_ITEM_EXTRA_INFO_AUTO_INTEREST_DEPOSIT,
                    DOCUMENT_ITEM_EXTRA_INFO_DEPOSIT_ONACCOUNT_INTEREST_CONTRADICTION_REMOVAL = d.DOCUMENT_ITEM_EXTRA_INFO_DEPOSIT_ONACCOUNT_INTEREST_CONTRADICTION_REMOVAL,
                    DOCUMENT_ITEM_EXTRA_INFO_EVENT_TYPE_NOTINO = d.DOCUMENT_ITEM_EXTRA_INFO_EVENT_TYPE_NOTINO,
                    DOCUMENT_ITEM_EXTRA_INFO_GROUP_PAYMENT_SMS_DESCRIPTION = d.DOCUMENT_ITEM_EXTRA_INFO_GROUP_PAYMENT_SMS_DESCRIPTION,
                    DOCUMENT_ITEM_EXTRA_INFO_IGNORE_STAGNANT_STATE = d.DOCUMENT_ITEM_EXTRA_INFO_IGNORE_STAGNANT_STATE,
                    DOCUMENT_ITEM_EXTRA_INFO_OWNER_TYPE_NOTINO = d.DOCUMENT_ITEM_EXTRA_INFO_OWNER_TYPE_NOTINO,
                    DOCUMENT_ITEM_EXTRA_INFO_SKIP_DEPOSIT_TYPE_BEHAVIOR_DEBTOR_CREDITOR_VALIDATION = d.DOCUMENT_ITEM_EXTRA_INFO_SKIP_DEPOSIT_TYPE_BEHAVIOR_DEBTOR_CREDITOR_VALIDATION,
                    DOCUMENT_ITEM_EXTRA_INFO_SPECIAL_COMMENT = d.DOCUMENT_ITEM_EXTRA_INFO_SPECIAL_COMMENT,
                    GateSequence = d.GateSequence,
                    OperatorCode = d.OperatorCode,
                    OptionalDescription = d.OptionalDescription,
                    PspCompanyName = d.PspCompanyName,
                    PursuitNumber = d.PursuitNumber,
                    SmsDepositCustomersId = d.SmsDepositCustomersId,
                    SmsDepositId = d.SmsDepositId,
                    SmsDepositNumber = d.SmsDepositNumber,
                    SmsDepositTypeHasSupporter = d.SmsDepositTypeHasSupporter,
                    SOURCE_OF_ACCOUNT_LOAD_BALANCE_TARGET = d.SOURCE_OF_ACCOUNT_LOAD_BALANCE_TARGET,
                    SrcDepositNumber = d.SrcDepositNumber,
                    SrcIban = d.SrcIban,
                    SupporterInfo = d.SupporterInfo,
                    TerminalNumber = d.TerminalNumber,
                    Tool = d.Tool,
                    TransactionFirstName = d.TransactionFirstName,
                    TransactionLastName = d.TransactionLastName,
                    UpdateLastTransactionDate = d.UpdateLastTransactionDate,
                    BillSerial = d.BillSerial,

                }).ToList()
            };
            return new List<ResultDataModelV2>() { ResultDataModelRecord };
        }

    }

    public class StatementV2
    {
        public string UserName { get; set; }
        public string DebtorAmount { get; set; }
        public string BranchCode { get; set; }
        public string MachineIP { get; set; }
        public string DepositNumber { get; set; }
        public string Amount { get; set; }
        public string DocNumber { get; set; }
        public string TransactionAmount { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string Description { get; set; }
        public string UserCode { get; set; }
        public string CurrencyName { get; set; }
        public string TransactionCode { get; set; }
        public string TypeTrx { get; set; }
        public string CreditorAmount { get; set; }
        public string TransferMoneyBillNumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public String Type { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public String Scope { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public String ItemType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public String ItemScope { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public String InitDocumentNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public String ChequeNumbers { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string ItemUserMetaData { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string UserMetaData { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string ItemSystemMetaData { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SystemMetaData { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SequenceCounter { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string BankName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string TransactionSideDestDepositNum { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SideAccountNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string AcquireName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string TransactionSideFirstName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string GateType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SideImd { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string BankCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string AcquirerImd { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string DestCardNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SideName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string DestDepositNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string TransactionSideSrcDepositNum { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string RRN { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string TransactionSideLastName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string AcquireCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string TransactionChannel { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string TerminalCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SrcCardNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SecondaryBillSerialNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string UniqueField { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SOURCE_OF_ACCOUNT_LOAD_BALANCE_TARGET { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string Tool { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string ChequeNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SrcIban { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string DestIban { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SmsDepositNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SmsDepositId { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SmsDepositCustomersId { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SmsDepositTypeHasSupporter { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string TransactionFirstName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string TransactionLastName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string TerminalNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string PspCompanyName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string BankbookCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string UpdateLastTransactionDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SrcDepositNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string SupporterInfo { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string AcquireBankCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string GateSequence { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string OptionalDescription { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string AcquireBankId { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string AcquireBankName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string PursuitNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string AccountNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string OperatorCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string CoreDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string DOCUMENT_ITEM_EXTRA_INFO_OWNER_TYPE_NOTINO { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string DOCUMENT_ITEM_EXTRA_INFO_EVENT_TYPE_NOTINO { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string DOCUMENT_ITEM_EXTRA_INFO_SPECIAL_COMMENT { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string DOCUMENT_ITEM_EXTRA_INFO_SKIP_DEPOSIT_TYPE_BEHAVIOR_DEBTOR_CREDITOR_VALIDATION { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string DOCUMENT_ITEM_EXTRA_INFO_IGNORE_STAGNANT_STATE { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string DOCUMENT_ITEM_EXTRA_INFO_AUTO_INTEREST_DEPOSIT { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string DOCUMENT_ITEM_EXTRA_INFO_GROUP_PAYMENT_SMS_DESCRIPTION { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)]
        [DefaultValue("")]
        public string DOCUMENT_ITEM_EXTRA_INFO_DEPOSIT_ONACCOUNT_INTEREST_CONTRADICTION_REMOVAL { get; set; }

        public string BillSerial { get; set; }

    }
}

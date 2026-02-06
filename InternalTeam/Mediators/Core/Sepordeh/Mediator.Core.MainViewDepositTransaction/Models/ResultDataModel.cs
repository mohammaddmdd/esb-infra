using Newtonsoft.Json;

namespace Mediator.Core.MainViewDepositTransaction.Models
{
    public class ResultDataModel
    {
        public DepositTransactionLogsResultData DepositInfo { get; set; }
        public List<DepositLogResultData> Statements { get; set; }

        public static List<ResultDataModel> Create(List<DepositTransactionLogs> response)
        {
            if (response == null)
            {
                return null;
            }
            return response.Select(d => new ResultDataModel
            {
                DepositInfo = new DepositTransactionLogsResultData
                {
                    Count = d.Count,
                    DepositNumber = d.DepositNumber,
                    Number = d.DepositType.Number,
                    Title = d.DepositType.Title,
                    DepositTypeKind = d.DepositType.DepositTypeKind,
                    IsSpecial = d.DepositType.IsSpecial,
                    WithdrawRight = d.DepositType.WithdrawRight,
                    DepositRight = d.DepositType.DepositRight,
                    HasSupporter = d.DepositType.HasSupporter,
                    CanOverWithdraw = d.DepositType.CanOverWithdraw,
                    CanOpenDeposit = d.DepositType.CanOpenDeposit,
                    IsExternal = d.DepositType.IsExternal,
                    ParentNumber = d.DepositType.ParentNumber,
                    CurrentAmount = d.CurrentAmount,
                    CurrentWithdrawableAmount = d.CurrentWithdrawableAmount,
                    CurrencyName = d.CurrencyVO.CurrencyName,
                    CurrencySwiftCode = d.CurrencyVO.CurrencySwiftCode,
                    CurrencyISOCode = d.CurrencyVO.CurrencyISOCode,
                },
                Statements = d.Logs?.DepositLogVO?.Select(x => new DepositLogResultData
                {
                    UserName = x.UserName,
                    DebtorAmount = x.DebtorAmount,
                    CreditorAmount = x.CreditorAmount,
                    BranchCode = x.BranchCode,
                    MachineIP = x.MachineIP,
                    DepositNumber = x.DepositNumber,
                    Amount = x.Amount,
                    DocNumber = x.EventTypeName,
                    TransactionAmount = x.TransactionAmount.ToString(),
                    Date = x.Date,
                    Time = x.Time,
                    Description = x.Description,
                    UserCode = x.UserCode,
                    CurrencyName = x.CurrencyName,
                    TransactionCode = x.TransactionCode,
                    TypeTrx = x.Type,
                    TransferMoneyBillNumber = x.OtherValues?.GetValue("transferMoneyBillNumber"),
                    Type = string.IsNullOrEmpty(x.OtherValues?.GetValue("type")) ? null : x.OtherValues?.GetValue("type"),
                    Scope = string.IsNullOrEmpty(x.OtherValues?.GetValue("scope")) ? null : x.OtherValues?.GetValue("scope"),
                    ItemType = string.IsNullOrEmpty(x.OtherValues?.GetValue("itemType")) ? null : x.OtherValues?.GetValue("itemType"),
                    ItemScope = string.IsNullOrEmpty(x.OtherValues?.GetValue("itemScope")) ? null : x.OtherValues?.GetValue("itemScope"),
                    SecondaryBillSerialNumber = string.IsNullOrEmpty(x.OtherValues?.GetValue("secondaryBillSerialNumber")) ? null : x.OtherValues?.GetValue("secondaryBillSerialNumber"),
                    UniqueField = string.IsNullOrEmpty(x.OtherValues?.GetValue("uniqueField")) ? null : x.OtherValues?.GetValue("uniqueField"),
                    InitDocumentNumber = string.IsNullOrEmpty(x.OtherValues?.GetValue("initDocumentNumber")) ? null : x.OtherValues?.GetValue("initDocumentNumber"),
                    ChequeNumbers = string.IsNullOrEmpty(x.OtherValues?.GetValue("chequeNumbers")) ? null : x.OtherValues?.GetValue("chequeNumbers"),
                    ItemUserMetaData = string.IsNullOrEmpty(x.OtherValues?.GetValue("itemUserMetaData")) ? null : x.OtherValues?.GetValue("itemUserMetaData"),
                    UserMetaData = string.IsNullOrEmpty(x.OtherValues?.GetValue("userMetaData")) ? null : x.OtherValues?.GetValue("userMetaData"),
                    ItemSystemMetaData = string.IsNullOrEmpty(x.OtherValues?.GetValue("itemSystemMetaData")) ? null : x.OtherValues?.GetValue("itemSystemMetaData"),
                    SystemMetaData = string.IsNullOrEmpty(x.OtherValues?.GetValue("systemMetaData")) ? null : x.OtherValues?.GetValue("systemMetaData"),
                    SequenceCounter = string.IsNullOrEmpty(x.OtherValues?.GetValue("sequenceCounter")) ? null : x.OtherValues?.GetValue("sequenceCounter"),
                    BankName = string.IsNullOrEmpty(x.OtherValues?.GetValue("bankName")) ? null : x.OtherValues?.GetValue("bankName"),
                    TransactionSideDestDepositNum = string.IsNullOrEmpty(x.OtherValues?.GetValue("transactionSideDestDepositNum")) ? null : x.OtherValues?.GetValue("transactionSideDestDepositNum"),
                    SideAccountNumber = string.IsNullOrEmpty(x.OtherValues?.GetValue("sideAccountNumber")) ? null : x.OtherValues?.GetValue("sideAccountNumber"),
                    AcquireName = string.IsNullOrEmpty(x.OtherValues?.GetValue("acquireName")) ? null : x.OtherValues?.GetValue("acquireName"),
                    TransactionSideFirstName = string.IsNullOrEmpty(x.OtherValues?.GetValue("transactionSideFirstName")) ? null : x.OtherValues?.GetValue("transactionSideFirstName"),
                    GateType = string.IsNullOrEmpty(x.OtherValues?.GetValue("gateType")) ? null : x.OtherValues?.GetValue("gateType"),
                    SideImd = string.IsNullOrEmpty(x.OtherValues?.GetValue("sideImd")) ? null : x.OtherValues?.GetValue("sideImd"),
                    BankCode = string.IsNullOrEmpty(x.OtherValues?.GetValue("bankCode")) ? null : x.OtherValues?.GetValue("bankCode"),
                    AcquirerImd = string.IsNullOrEmpty(x.OtherValues?.GetValue("acquirerImd")) ? null : x.OtherValues?.GetValue("acquirerImd"),
                    DestCardNumber = string.IsNullOrEmpty(x.OtherValues?.GetValue("destCardNumber")) ? null : x.OtherValues?.GetValue("destCardNumber"),
                    SideName = string.IsNullOrEmpty(x.OtherValues?.GetValue("sideName")) ? null : x.OtherValues?.GetValue("sideName"),
                    DestDepositNumber = string.IsNullOrEmpty(x.OtherValues?.GetValue("destDepositNumber")) ? null : x.OtherValues?.GetValue("destDepositNumber"),
                    TransactionSideSrcDepositNum = string.IsNullOrEmpty(x.OtherValues?.GetValue("transactionSideSrcDepositNum")) ? null : x.OtherValues?.GetValue("transactionSideSrcDepositNum"),
                    RRN = string.IsNullOrEmpty(x.OtherValues?.GetValue("rrn")) ? null : x.OtherValues?.GetValue("rrn"),
                    TransactionSideLastName = string.IsNullOrEmpty(x.OtherValues?.GetValue("transactionSideLastName")) ? null : x.OtherValues?.GetValue("transactionSideLastName"),
                    AcquireCode = string.IsNullOrEmpty(x.OtherValues?.GetValue("acquireCode")) ? null : x.OtherValues?.GetValue("acquireCode"),
                    TransactionChannel = string.IsNullOrEmpty(x.OtherValues?.GetValue("transactionChannel")) ? null : x.OtherValues?.GetValue("transactionChannel"),
                    TerminalCode = string.IsNullOrEmpty(x.OtherValues?.GetValue("terminalCode")) ? null : x.OtherValues?.GetValue("terminalCode"),
                    SrcCardNumber = string.IsNullOrEmpty(x.OtherValues?.GetValue("srcCardNumber")) ? null : x.OtherValues?.GetValue("srcCardNumber"),
                    SrcIban = string.IsNullOrEmpty(x.OtherValues?.GetValue("srcIban")) ? null : x.OtherValues?.GetValue("srcIban"),
                    DestIban = string.IsNullOrEmpty(x.OtherValues?.GetValue("destIban")) ? null : x.OtherValues?.GetValue("destIban"),
                    SrcDepositNumber = string.IsNullOrEmpty(x.OtherValues?.GetValue("srcDepositNumber")) ? null : x.OtherValues?.GetValue("srcDepositNumber")
                }).ToList(),
            }).ToList();
        }
    }

    public class ResultDataModelForStatementInquiryRequest
    {
        public string DebtorAmount { get; set; }
        public string BranchCode { get; set; }
        public string Amount { get; set; }
        public string EventTypeName { get; set; }
        public string TransactionAmount { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string Description { get; set; }
        public string CreditorAmount { get; set; }

        public static List<ResultDataModelForStatementInquiryRequest> Create(List<DepositLogVO> response)
        {
            if (response == null)
            {
                return null;
            }
            return response.Select(x => new ResultDataModelForStatementInquiryRequest
            {
                DebtorAmount = x.DebtorAmount,
                BranchCode = x.BranchCode,
                Amount = x.Amount,
                EventTypeName = x.EventTypeName,
                TransactionAmount = x.TransactionAmount.ToString(),
                Date = x.Date,
                Time = x.Time,
                Description = x.Description,
                CreditorAmount = x.CreditorAmount,
            }).ToList();
        }
    }

    public class DepositLogResultData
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
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public String Type { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public String Scope { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public String ItemType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public String ItemScope { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public String InitDocumentNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public String ChequeNumbers { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ItemUserMetaData { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string UserMetaData { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ItemSystemMetaData { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SystemMetaData { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SequenceCounter { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BankName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionSideDestDepositNum { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SideAccountNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AcquireName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionSideFirstName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string GateType { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SideImd { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BankCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AcquirerImd { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DestCardNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SideName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DestDepositNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionSideSrcDepositNum { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RRN { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionSideLastName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AcquireCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionChannel { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TerminalCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SrcCardNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SecondaryBillSerialNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string UniqueField { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SrcIban { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DestIban { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SrcDepositNumber { get; set; }
    }

    public class DepositTransactionLogsResultData
    {
        public string Count { get; set; }
        public string DepositNumber { get; set; }
        public string Number { get; set; }
        public string Title { get; set; }
        public string DepositTypeKind { get; set; }
        public bool IsSpecial { get; set; }
        public bool WithdrawRight { get; set; }
        public bool DepositRight { get; set; }
        public bool HasSupporter { get; set; }
        public bool CanOverWithdraw { get; set; }
        public bool CanOpenDeposit { get; set; }
        public bool IsExternal { get; set; }
        public string ParentNumber { get; set; }
        public string CurrentAmount { get; set; }
        public string CurrentWithdrawableAmount { get; set; }
        public string CurrencyName { get; set; }
        public string CurrencyISOCode { get; set; }
        public string CurrencySwiftCode { get; set; }
    }
}

using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mediator.Infra.Fraud.SelfCall
{
    public class PolReq
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string TransactionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string Identifier { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(1::3)=>1194")]
        public int IdentifierType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string CustomerNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(1::)=>1194")]
        public long Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string DestIBAN { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(1::5)=>1194")]
        public int TerminalType { get; set; }

        public string Description { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int PurposeCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool WithOutInquiry { get; set; }

        public string CreditorFullName { get; set; }

        public string PaymentId { get; set; }

        public string EffectiveDate { get; set; }

        public string PaymentOrderIdentity { get; set; }

        internal void Validate()
        {
            if (!string.IsNullOrWhiteSpace(EffectiveDate) && (!Regex.IsMatch(EffectiveDate, @"^(\d{4})/(\d{2})/(\d{2})-(\d{2}):(\d{2}):(\d{2})$") || !PersianDateTimeHelper.TryParse(EffectiveDate + ".000", out _)))
                throw new MediatorException("InvalidInputRequest", 1038, new List<ErrorItem>() { new ErrorItemWithValue { Code = 1207, ParamName = "EffectiveDate", ParamPath = "EffectiveDate", Values = new List<object> { EffectiveDate } } });
        }

    }
    public class PayaReq
    {
        private string detailType;

        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }
        public string TransactionBillNumber { get; set; } = "";

        public string DestinationIban { get; set; }

        public string RecieverFullName { get; set; }

        public string TransactionDate { get; set; }

        public string SourceDepNum { get; set; }

        public string Description { get; set; }

        public string SrcComment { get; set; }

        public string DestComment { get; set; }

        public string TransactionId { get; set; }

        public string NationalCode { get; set; }

        public string PhoneNumber { get; set; }

        public string MobileNumber { get; set; }

        public string Address { get; set; }
        public string CommissionDepositNumber { get; set; }

        public string DestBankCode
        {
            get
            {
                return DestinationIban.ToUpper().Replace("IR", "").Substring(3, 2);
            }
        }

        public string DetailType
        {
            get => Enum.TryParse<DetailTypeEnum>(detailType, out var _detailType) ? ((int)_detailType).ToString() : "";
            set => detailType = value;
        }


        public bool IsAutoVerify { get; set; }
        public bool Reversible { get; set; } = true;
        public string CustomerNumber { get; set; } = "";
        public string SourceTMBillNumber { get; set; } = "";
        public string SenderReturnDepositNumber { get; set; } = "";
        public string UserName { get; set; }
        public string Password { get; set; }
        public string CurrentBranch { get; set; }
        public string Client { get; set; }
        public string FullName { get; set; }
        public string ShahabCode { get; set; }
        public string PostalCode { get; set; }
        public string Nationality { get; set; }
        public string SentToCentralBankIban { get; set; }
        public bool IsFromBox { get; set; }
        public string TransactionChannelType { get; set; }
        public bool? IsGroupCT { get; set; }
        public DateTime? RegistrationDate { get; set; }
    }

    public class SatnaReq
    {
        public long Amount { get; set; }
        public string DestionationDepNum { get; set; }
        public string DestinationDepNum { get; set; }
        public string RecieverName { get; set; }
        public string RecieverLastname { get; set; }
        public string TransactionDate { get; set; }
        public string SourceDepNum { get; set; }
        public string Description { get; set; }
        public string CommissionDepositNumber { get; set; }
        private string detailType;
        public string DetailType
        {
            get => Enum.TryParse<DetailTypeEnum>(detailType, out var _detailType) ? ((int)_detailType).ToString() : "";
            set => detailType = value;
        }
        public string TransactionId { get; set; }
        public string DestBankCode
        {
            get
            {
                var desDep = string.IsNullOrWhiteSpace(DestinationDepNum) ? DestionationDepNum : DestinationDepNum;
                return desDep.Substring(5, 2);
            }
        }
        public bool? IsAutoVerify { get; set; }
        public bool? AutoConfirmRequest { get; set; }
        public bool Reversible { get; set; } = true;
        public string TransactionBillNumber { get; set; }
        public string SenderReturnDepositNumber { get; set; } = "";
        public string SenderCustomerNumber { get; set; } = "";
        public string UserName { get; set; }
        public string Password { get; set; }
        public string CurrentBranch { get; set; }
        public string Client { get; set; }
        public string SentToCentralBankIban { get; set; }
        public string SenderShahabCode { get; set; }
        public string SenderPostalCode { get; set; }
        public string SenderNationalCode { get; set; }
        public string SenderNameOrCompanyType { get; set; }
        public string SenderFamilyNameOrCompanyName { get; set; }
        public bool IsFromBox { get; set; }
        public string AsyncTrackerId { get; set; }
        public string SourceTMBillNumber { get; set; }
    }

    public class SpecialIssueDoc
    {
        public string TransactionID { get; set; }
        public string PersonnelCode { get; set; }
        public string TransferBillNumber { get; set; }
        public string TransactionChannel { get; set; }
        public string TerminalCode { get; set; }

        public List<DocumentItem> DocumentItem { get; set; }
        public List<Detail> SystemMetaData { get; set; }
    }

    public class DocumentItem
    {
        public bool IsDeptor { get; set; }
        public string AccountNumber { get; set; }
        public string DocumentItemType { get; set; }
        public string BranchCode { get; set; }
        public long Amount { get; set; }
        public string IsoCode { get; set; }
        public string GateType { get; set; }
        public string SequenceCounter { get; set; }
        public string RRN { get; set; }
        public string AcquireBankId { get; set; }
        public string ItemSOC { get; set; }

    }
    public class Creditor
    {
        //public (string docType, string faName, string accountNumber) DocumentType { get; set; }// = "DEPOSIT";
        public readonly string IsDebtor = "false";

        //[JsonProperty(Required = Required.Always)]
        public string DestinationAccount { get; set; }
        public long DestinationAmount { get; set; }
        public string DestinationComment { get; set; }
        public string DestinationSerialNumber { get; set; }
        public string DocumentItemType { get; set; }
        public string DocumentItemTypeName { get; set; }
        public string BranchCode { get; set; }
        public string PersonnelCode { get; set; }
    }
    public class IssueDoc
    {
        public string SourceAccount { get; set; }
        public long? SourceAmount { get; set; }
        public string BranchCode { get; set; }
        public string SourceComment { get; set; }
        public string DocumentItemType { get; set; }
        public string PersonnelCode { get; set; }
        public string DocumentItemTypeName { get; set; }
        public List<Creditor> Creditors { get; set; }
        public string TitleComment { get; set; }
        public string TransactionId { get; set; }
        public string BillId { get; set; }
        public string PayId { get; set; }
        // public string JsonData { get; set; }
        // public IssueDocuemntResponse TransactionResponse { get; set; }
        public string CreditorCommand { get; set; }
        public string CreditorComment { get; set; }
        public string DebtorCommand { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string CurrentBranch { get; set; }
        public string Client { get; set; }
        // FOR SPECIAL ISSUE DOCUMENT
        public string TransferBillNumber { get; set; }
        public string DocumentTitle { get; set; }
        public List<DocumentItem> DocumentItem { get; set; }
        public string TerminalCode { get; set; }
        public string TransactionChannel { get; set; }
        public List<Detail> UserMetaData { get; set; }
        public bool? FromCMS { get; set; }
        public string DocumentTemplateCode { get; set; }
        public bool ShowDocumentNumber { get; set; }
        public bool DeactiveBillNumStarPrefix { get; set; }
        public string DocumentExtraInfoIgnoreSayahBizCheck { get; set; }
        public string TransactionType { get; set; }
        public string BusinessCode { get; set; }
        public bool Reversible { get; set; } = true;
        public string ApiKey { get; set; }
        public string Ip { get; set; }
        public List<Detail> SystemMetaData { get; set; }

    }
    public class Detail
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
    public class DocItem
    {
        public string Deposit { get; set; }
        public string Iban { get; set; }
        public long Amount { get; set; }
        public int IsDebtor { get; set; }
        public List<string> NationalCodes { get; set; }
        public string DepositOrIban { get; set; }
    }
    public class Fraud
    {
        public Fraud(string businessIdInput)
        {
            businessId = businessIdInput;
        }

        public string TransactionDatetime { get; set; } = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        public string businessId { get; set; } = "PASARGAD";
        public string sysName { get; set; } = "ESB";
        public bool FailOrReverse { get; set; } = false;
        public string TransactionDate { get; set; }
        public string TRANSACTIONID { get; set; }
        public string UserId { get; set; }
        public string TransactionBillNumber { get; set; }
        public string srcAccountNumber { get; set; }
        public string destAccountNumber { get; set; }
        public string srcIBan { get; set; }
        public string destIBan { get; set; }
        public string DocumentItemType { get; set; }
        public string BranchCode { get; set; }
        public long TRANSACTIONAMOUNT { get; set; }
        public int IsDebtor { get; set; }
        public string TransactionChannel { get; set; }
        public string TerminalCode { get; set; }
        public string ItemSOC { get; set; }
        public string IsoCode { get; set; }
        public string GateType { get; set; }
        public string SequenceCounter { get; set; }
        public string RefrenceNumber { get; set; }
        public string AcquireBankId { get; set; }
        public string DetailType { get; set; }
        public string ShahabCode { get; set; }
        /// <summary>
        /// Extra not important
        /// </summary>
        public string SentToCentralBankIban { get; set; }
        public string IsFromBox { get; set; }
        public string CurrencyId { get; set; }
        public List<string> SrcCustomerNumber { get; set; }
        public List<string> DestCustomerNumber { get; set; }
        public List<string> SrcNationalCode { get; set; }
        public List<string> DestNationalCode { get; set; }

        /// <summary>
        /// just for GetOwnerAndSignerDeposit api
        /// </summary>
        public List<string> DepositNumberOrIBAN { get; set; }
        public int TRANSACTIONTYPE { get; set; }
        public string TRANSACTIONTYPENAME { get; set; }
        public List<string> SourceIBans { get; set; }
        public List<string> DestIBans { get; set; }
        public List<string> SourceDeposits { get; set; }
        public List<string> DestDeposits { get; set; }
    }

    public class Response
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<InnerResponse> ResultData { get; set; }
    }

    public class InnerResponse
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
    }
}

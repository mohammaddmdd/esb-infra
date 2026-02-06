namespace Fanap.IPG.Common.JsonObject
{
    public class IsPayedBillInput
    {
        public int MerchID { get; set; }
        public int TermID { get; set; }
        public string TimeStamp { get; set; }
        public string BillID { get; set; }
        public string PayID { get; set; }
    }

    public class ShopInput
    {
        public int MerchID { get; set; }
        public int TermID { get; set; }
        public string TimeStamp { get; set; }
        public TerminalsInput[] TerminalsIpnut { get; set; }
    }

    public class TerminalsInput
    {
        public string AccountNumber { get; set; }
        public bool Agent { get; set; }
        public string AgentCode { get; set; }
        public long AuthorizationProfile { get; set; }
        public string Address { get; set; }
        public long BankId { get; set; }
        public string BirthDate { get; set; }
        public long Category { get; set; }      
        public long City { get; set; }
        public long Code { get; set; }
        public string ContactFirstName { set; get; }
        public string ContactLastName { set; get; }
        public string ContactWebSiteAddress { set; get; }
        public string ContactWebSiteEmail { set; get; }
        public string ContractNumber { get; set; }
        public long Country { get; set; }
        public bool Error { get; set; }
        public string EconomicCode { get; set; }
        public bool Enabled { get; set; }
        public string EndDate { get; set; }
        public int EntryNumber { get; set; }
        public string EstablishDate { get; set; }
        public long FeeProfile { get; set; }
        public string ForeignNumber { get; set; }
        public bool ForeignPartner { get; set; }
        public bool HasMandatoryFee { get; set; }
        public string IdNumber { get; set; }
        public string JustificationNumber { get; set; }
        public string JustificationRefrence { get; set; }
        public string LeaseDate { get; set; }
        public bool Legal { get; set; }
        public int MainAgent { get; set; }
        public string MainAgentDescription { get; set; }
        public bool MainAgentEnable { get; set; }
        public string MobileAreaCode { get; set; }
        public string MobileNumber { get; set; }
        public string Name { get; set; }
        public string NameEn { get; set; }
        public long NationalId { get; set; }
        public long NationalNumber { get; set; }
        public bool OtherAccount { get; set; }
        public long Owner { get; set; }
        public long ParentGroup { get; set; }
        public string PassportCode { get; set; }
        public string PassportValidDate { get; set; }
        public POSInput[] PosTerminals { get; set; }
        public string PostalCode { get; set; }
        public string PhoneNumberAreaCode { get; set; }
        public string PhoneNumber { get; set; }
        public string StartDate { get; set; }
        public string ShabaAccount { get; set; }
        public long State { get; set; }
        public long Visitor { get; set; }
        public sbyte VisitorType { get; set; }

    }

    public class POSInput 
    {
        public long AuthorizationProfile { get; set; }
        public long ClearingProfile { get; set; }
        public long Code { get; set; }
        public long Configuration { get; set; }
        public sbyte ConnectionType { get; set; }
        public string Description { get; set; }
        public long DiscountProfile { get; set; }
        public string DocumentDescriptionPattern { get; set; }
        public bool Enabled { get; set; }
        public int EntryNumber { get; set; }
        public long FeeProfile { get; set; }
        public long LotteryPolicy { get; set; }
        public long Owner { get; set; }
        public long ParentGroup { get; set; }
        public string RegistrationNumber { get; set; }
        public long SecurityProfile { get; set; }
        public string SerialNo { get; set; }
        public sbyte Status { get; set; }
        public long Tms2TMSGroup { get; set; }
        public string TransactionNumberPattern { get; set; }
    }

    public class ShopInputs
    {
        public int MerchID { get; set; }
        public int TermID { get; set; }
        public string TimeStamp { get; set; }
        public string ShopAndTerminalsIpnuts { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
    }

    public class OrganizationOrInstituteInputs
    {
        public string TimeStamp { get; set; }
        public string XmlInputs { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string IP { get; set; }
    }

    public class OfflineLottoryInputs
    {
        public int MerchID { get; set; }
        public int TermID { get; set; }
        public string TimeStamp { get; set; }
        public string OrgiTermID { get; set; }
        public string IsMerchantWinner { get; set; }
        public string IsCardHolderWinner { get; set; }
    }

    public class GetReservedCodeInputs
    {
        public int MerchID { get; set; }
        public int TermID { get; set; }
        public string TimeStamp { get; set; }
        public string Type { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
    }

    public class GetTerminalKey
    {
        public int MerchID { get; set; }
        public int TermID { get; set; }
        public string TimeStamp { get; set; }
        public string SerialNumber { get; set; }
        public string TerminalCode { get; set; }
        public string TerminalType { get; set; }
        public string Token { get; set; }
    }

    public class UpdateTerminalStatus
    {
        public int MerchID { get; set; }
        public int TermID { get; set; }
        public string TimeStamp { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string IP { get; set; }
        public string TerminalTypeID { get; set; }
        public string Code { get; set; }
        public string UpdateStatusTypeID { get; set; }
    }

    public class InsertOnTableBsiAccBranch
    {
        public int MerchID { get; set; }
        public int TermID { get; set; }
        public string TimeStamp { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string IP { get; set; }
        public BsiAccBranchBean BsiAccBranchBean { get; set; }
    }

    public class InsertUnknownTransaction
    {
        public int MerchID { get; set; }
        public int TermID { get; set; }
        public string TimeStamp { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string IP { get; set; }
        public ShaparakEnDataBean sh_bean { get; set; }
    }

    public class UpdateUnknownTransaction
    {
        public int MerchID { get; set; }
        public int TermID { get; set; }
        public string TimeStamp { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string IP { get; set; }
        public ShaparakEnDataBean bean { get; set; }
        public string[] ids { get; set; }
    }

    public class UpdateATMCurrency
    {
        public int MerchID { get; set; }
        public int TermID { get; set; }
        public string TimeStamp { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string IP { get; set; }
        public string curRate { get; set; }
        public string id { get; set; }
    }

    public class ShaparakEnDataBean
    {
        public string terminalId { get; set; }
        public string amount { get; set; }
        public string seqCntr { get; set; }
        public string destBankId { get; set; }
        public string appPan { get; set; }
        public string trxType { get; set; }
        public string terminalTypeId { get; set; }
        public string clearingState { get; set; }
        public string trxDayDate { get; set; }
        public string trxDayDate_Date { get; set; }
        public string ifxId { get; set; }
        public string trxId { get; set; }
        public string lifeCycleId { get; set; }
        public string thirdPartyTerminalId { get; set; }
        public string cardSerialNo { get; set; }
        public string field63 { get; set; }
        public string startOperationDt { get; set; }
        public string origTrnTypeCode { get; set; }
        public string actualclrstate { get; set; } 
        public string date_en { get; set; }
        public string resultDt { get; set; }
        public string shaparak_clr_date { get; set; }
        public string shaparakclrstate { get; set; }
    }

    public class BsiAccBranchBean
    {
        public string account_holder { get; set; }
        public string account { get; set; }
        public string state { get; set; }
        public string supervisor { get; set; }
        public string branch { get; set; }
    }

    public class SelectUnknownTransaction
    {
        public int MerchID { get; set; }
        public int TermID { get; set; }
        public string TimeStamp { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string IP { get; set; }
        public string Conditions { get; set; }
    }


    public class SwitchAppPan
    {
        public string UserName{ get; set; }
        public string Password{ get; set; }
        public string IP{ get; set; }
        public string[] EncPanIndex { get; set;}

        public int MerchID { get; set; }
        public int TermID { get; set; }
        public string TimeStamp { get; set; }
    }

    public class InvoiceParameters
    {
        public string InvoiceNumber { get; set; }
        public string InvoiceDate { get; set; }
        public int MerchId { get; set; }
        public int TermId { get; set; }
        public string TimeStamp { get; set; }
    }

    public class InvoiceUIDParameters
    {
        public long InvoiceUID { get; set; }
        public string TimeStamp { get; set; }
    }

}   

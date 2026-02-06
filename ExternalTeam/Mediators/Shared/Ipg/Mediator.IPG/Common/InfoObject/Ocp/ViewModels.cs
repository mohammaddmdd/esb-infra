using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Fanap.IPG.Common.InfoObject.Ocp
{
    public class OcpCustomerAssuranceViewModel
    {
        public long Id { get; set; }
        public string CustomerID { get; set; }
        public string AssuranceNumber { get; set; }
        public string AssuranceIdentifier { get; set; }
        public string EditorUserName { get; set; }
        public string EditorBranchCode { get; set; }
        public DateTime RegistrationDate { get; set; }
        public decimal? AssuranceValue { get; set; }
        public decimal? AssuranceUsedCost { get; set; }
        public decimal? PercentageUsed { get; set; }
        public bool IsUsed { get; set; }
        public bool IsOthersAssurance { get; set; }
        public string CustomerCreditHistoryId { get; set; }
    }

    public class GetCustomerDeptResult
    {
        public int CountOfInstallments { get; set; }
        public decimal SumOfDept { get; set; }
    }

    public class OcpSearchParams
    {
        public bool CustomerNoChecked { get; set; }
        public bool InvoiceNoChecked { get; set; }
        public bool InvoiceUidChecked { get; set; }
        public string SearchValue { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string SelectedStatus { get; set; }
        public string SelectedTransactionResult { get; set; }
        public string CustomerId { get; set; }
        public bool TransferIdChecked { get; set; }
    }

    public class GetOcpInstallmentsReportResult
    {
        public long? InvoiceUID { get; set; }
        public int? InstallmentID { get; set; }

        public decimal Amount { get; set; }
        public DateTime DateTime { get; set; }
        public int? Status { get; set; }
        public string CustomerID { get; set; }
        public byte? JobTriesCount { get; set; }
        public string Description { get; set; }
        public string InvoiceNumber { get; set; }
    }

    public class GetOcpTransferReportResult
    {
        public long? InvoiceUID { get; set; }
        public int? InstallmentID { get; set; }
        public string AccountFrom { get; set; }
        public string AccountTo { get; set; }
        public decimal Amount { get; set; }
        public DateTime DateTime { get; set; }
        public int? TransferType { get; set; }
        public string CustomerID { get; set; }
        public bool Result { get; set; }
        public bool ResultFa { get; set; }
        public string CommentFrom { get; set; }
        public string CommentTo { get; set; }
        public string ErrorDetail { get; set; }
        public string DocumentNumber { get; set; }
        public string TransactionNumber { get; set; }
        public string InvoiceNumber { get; set; }
        public long TransferId { get; set; }
        public string MbsPaymentId { get; set; }
        public decimal? IncludedBankcommissionAmount { get; set; }
        public long trid { get; set; }
        public string BankSettlementComment { get; set; }
        public bool? IsBankSettlement { get; set; }
        public string CustomerName { get; set; }
        public string MerchantName { get; set; }
    }

    [Serializable]
    public class OcpInvoiceDetailViewModel
    {
        public string InvoiceUID { get; set; }
        public string InvoiceNumber { get; set; }
        public string InvoiceDate { get; set; }
        public string TimeStamp { get; set; }
        public string Amount { get; set; }
        public string RedirectAddress { get; set; }
        public string MerchantName { get; set; }
        public string MerchantEnName { get; set; }
        public string MerchantCode { get; set; }
        public string TerminalCode { get; set; }
        public string Sign { get; set; }
        public string Action { get; set; }
        public DateTime CreateDate { get; set; }
        public string WebSiteUrl { get; set; }
        public string OcpInstallmentList { get; set; }
        public string OcpPrimaryAmount { get; set; }
        public string OcpCustomerID { get; set; }
        public string PreSettlementList { get; set; }
        public string ClientIP { get; set; }
        public int? VerificationState { get; set; }
        public bool? IsChecked { get; set; }
        public DateTime? TransactionDate { get; set; }
    }

    public class OcpMbsTransferMoneyViewModel
    {
        public long Id { get; set; }
        public long? InvoiceUID { get; set; }
        public int? InstallmentID { get; set; }
        public string AccountFrom { get; set; }
        public string AccountTo { get; set; }
        public decimal Amount { get; set; }
        public string CommentFrom { get; set; }
        public string CommentTo { get; set; }
        public int CurrencyCode { get; set; }
        public DateTime DateTime { get; set; }
        public bool Result { get; set; }
        public bool IsReverse { get; set; }
        public string ExtraData { get; set; }
        public string ErrorDetail { get; set; }
        public bool IsPrimaryTransfer { get; set; }
        public string ErrorCode { get; set; }
        public string MbsPaymentId { get; set; }
    }

    public class InstallmentInfoViewModel
    {
        public int InstallmentId { get; set; }
        public decimal Amount { get; set; }
        public string Date { get; set; }
        public long? PodInvoiceFactorId { get; set; }
    }

    public class InstallmentInfo4Merchant
    {
        public int? Amount { get; set; }
        public DateTime Date { get; set; }
        public int InstallmentId { get; internal set; }
    }

    public class PreSettlementViewModel
    {
        public decimal Amount { get; set; }
        public string IsUsed { get; set; }
        public string ModifyAction { get; set; }
        public int PaidInstallmentsCount { get; set; }
        public int PreSettlementId { get; set; }
        public bool Selected { get; set; }
        public string TransactionDate { get; set; }
    }

    public class BaseViewModel
    {
         public string MessageType { get; set; }
         public string Message { get; set; }
         public bool? IsModelVaid { get; set; }
        public bool hasError { get; set; }
    }

    public class OcpViewModel : BaseViewModel
    {
        public string TransactionReferenceID { get; set; }
        public int? merchantCode { get; set; }
        public int? terminalCode { get; set; }
        public string redirectAddress { get; set; }
        public string timeStamp { get; set; }
        public string invoiceNumber { get; set; }
        public string invoiceDate { get; set; }
        public string action { get; set; }
        public int? ProductId { get; set; }
        public long? Amount { get; set; }
        public string sign { get; set; }
        public long PrimaryAmount { get; set; }
        public string OcpInterfaceGWUrl { get; set; }
        public List<InstallmentInfoViewModel> InstallmentsList { get; set; }
        public string InstallmentsRawXml { get; set; }
        public string InstallmentsBase64Xml { get; set; }
        public List<PreSettlementViewModel> PreSettlementsList { get; set; }
        public string PreSettlementsRawXml { get; set; }
        public string PreSettlementsBase64Xml { get; set; }
        public string invoiceUid { get; set; }
        public bool ShowInvoiceForm { get; set; }
        public OcpViewModel()
        {
            PreSettlementsList = new List<PreSettlementViewModel>();
            InstallmentsList = new List<InstallmentInfoViewModel>();
        }
    }

    public class MerchantInqueryViewModel : BaseViewModel
    {
        public string TransactionReferenceID { get; set; }
        public int? merchantCode { get; set; }
        public int? terminalCode { get; set; }
        public string timeStamp { get; set; }
        public string invoiceNumber { get; set; }
        //public string installmentId { get; set; }
        public string startDate { get; set; }
        public string endDate { get; set; }
        /// <summary>
        /// transactionReferenceID
        /// </summary>
        public string invoiceUid { get; set; }
        public string InstallmentsRawXml { get; set; }
        public string InstallmentsBase64Xml { get; set; }
        //public string PreSettlementsRawXml { get; set; }
        //public string PreSettlementsBase64Xml { get; set; }
        public int RequestKind { get; set; }
        public string sign { get; set; }
        public bool resultType { get; set; }
        public string InstallmentStatus { get; set; }
    }

    public class MerchantModifyViewModel : BaseViewModel
    {
         public int? merchantCode { get; set; }
        public int? terminalCode { get; set; }
 
        /// <summary>
        /// transactionReferenceID
        /// </summary>
        public string invoiceUid { get; set; }
        //public string InstallmentsRawXml { get; set; }
        public string invoiceUpdateListBase64Xml { get; set; }

       // public string PreSettlementsRawXml { get; set; }
        public string PreSettlementsUpdateListBase64Xml { get; set; }
        //public bool resultType { get; set; }
        //public int RequestKind { get; set; }
        public InqueryInvoiceViewModel InvoiceData { get; set; }
        public List<PreSettlementViewModel> PreSettlementsList { get; set; }
     }

    public class MbsSsoResponseCustomerViewModel
    {
        public string CustomerId { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerName { get; set; }
        public string CustomerType { get; set; }

        public MbsSsoResponseCustomerViewModel()
        {

        }

        public MbsSsoResponseCustomerViewModel(string customerId, string customerName, string customerPhone, string customerType = "1")
        {
            CustomerId = customerId;
            CustomerName = customerName;
            CustomerPhone = customerPhone;
            CustomerType = customerType;

        }

        public MbsSsoResponseCustomerViewModel(string customerInfoResponseCsv)
        {
            string[] cInfos = customerInfoResponseCsv.Split(',');
            long custId = 0;
            if (long.TryParse(cInfos[0], out custId))
                CustomerId = custId.ToString();

            CustomerName = cInfos[1];
            CustomerType = cInfos[2];
            CustomerPhone = cInfos[3];

        }
    }

    public class PodSsoResponseViewModel
    {
        public string CustomerId { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerName { get; set; }

        public PodSsoResponseViewModel()
        {

        }
        public PodSsoResponseViewModel(string customerId, string customerName, string customerPhone)
        {
            CustomerId = customerId;
            CustomerName = customerName;
            CustomerPhone = customerPhone;
        }
    }

    public class OcpCustomerViewModel
    {
        public string CustomerID { get; set; }
        public string MobileNumber { get; set; }
        public string Name { get; set; }
        public string CardNumber { get; set; }
        public DateTime? ContractEndDate { get; set; }
        public string DepositeNumberShortTerm { get; set; }

        //public string DepositeNumberLongTerm { get; set; }
        //public string AssuranceNumber { get; set; }
        //public string FileNumber { get; set; }

        public string Description { get; set; }
        public string NationalCode { get; set; }
        //public string TextBoxInitialCreditAmount { get; set; }
        public bool Allowed { get; set; }
        public string CreditNumber { get; set; }

        public OcpCustomerViewModel()
        {

        }

        public OcpCustomerViewModel(string customerId, string customerName, string customerPhone, string cardNumber, DateTime? contractEndDate, string depositeNumberShortTerm,
            //string depositeNumberLongTerm, 
            //string creditNumber,
            string description, string nationalCode,
            //string fileNumber,
            bool allowed)
        {
            CustomerID = customerId;
            Name = customerName;
            MobileNumber = customerPhone;
            CardNumber = cardNumber;
            ContractEndDate = contractEndDate;
            DepositeNumberShortTerm = depositeNumberShortTerm;
            //this.DepositeNumberLongTerm = depositeNumberLongTerm;
            //this.CreditNumber = creditNumber;
            Description = description;
            NationalCode = nationalCode;
            //this.FileNumber = fileNumber;
            Allowed = allowed;
        }

    }

    public class PreSettlementResult
    {
        public DateTime InvoiceCreationDateTime { get; set; }
        public decimal? PresettlmentAmount { get; set; }
        public string DocumentNumber { get; set; }
        public long InvoiceUID { get; set; }
        public string MerchantName { get; set; }
        public string InvoiceNumber { get; set; }
        public int MerchantTerminalId { get; set; }
        public string MerchantTerminalWebSiteUrl { get; set; }
        public decimal PrimaryAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal SettledInstallmentsAmount { get; set; }
        public int SettledInstallmentsCount { get; set; }
        public DateTime? PresettlmentDate { get; set; }
        public int AllInstallmentsCount { get; set; }
    }

    public class InvoiceReceiptResult
    {
        public DateTime InvoiceCreationDateTime { get; set; }
        public decimal? PresettlmentAmount { get; set; }
        public string PreSettlemenDocumentNumber { get; set; }
        public long InvoiceUID { get; set; }
        public string MerchantName { get; set; }
        public string InvoiceNumber { get; set; }
        public int MerchantTerminalId { get; set; }
        public string MerchantTerminalWebSiteUrl { get; set; }
        public decimal PrimaryAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal SettledInstallmentsAmount { get; set; }
        public int SettledInstallmentsCount { get; set; }
        public DateTime? PresettlmentDate { get; set; }
        public int AllInstallmentsCount { get; set; }
        public string OrderState { get; set; }
        public long? PreSettlementId { get; set; }
        public int MerchantId { get; set; }
        public string MerchantDepositNumber { get; set; }
    }

    public class resultObj
    {
        public string action { get; set; }
        public string invoiceNumber { get; set; }
        public string transactionReferenceID { get; set; }
        public string invoiceDate { get; set; }
        public int merchantCode { get; set; }
        public int terminalCode { get; set; }
        public bool result { get; set; }
        public string resultMessage { get; set; }
        public int traceNumber { get; set; }
        public string transactionDate { get; set; }
        public decimal amount { get; set; }
        public string documentNumber { get; set; }
        public List<InstalmentObj> instalments { get; set; }

        public string ToXML()
        {
            string res = "";
            res += "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n";
            res += "<resultObj>\n";
            res += "<result>" + result + "</result>\n";
            res += "<action>" + action + "</action>\n";
            res += "<transactionReferenceID>" + transactionReferenceID + "</transactionReferenceID>\n";
            res += "<invoiceNumber>" + invoiceNumber + "</invoiceNumber>\n";
            res += "<invoiceDate>" + invoiceDate + "</invoiceDate>\n";
            res += "<merchantCode>" + merchantCode + "</merchantCode>\n";
            res += "<terminalCode>" + terminalCode + "</terminalCode>\n";
            res += "<amount>" + amount + "</amount>\n";
            res += "<transactionDate>" + transactionDate + "</transactionDate>\n";
            res += "<documentNumber>" + documentNumber + "</documentNumber>\n";
            res += "<instalments>\n";

            for (int i = 0; i < instalments.Count; i++)
            {
                res += "<instalment>\n";
                res += "<invoiceUID>" + instalments[i].invoiceUID + "</invoiceUID>\n";
                res += "<instalmentID>" + instalments[i].instalmentID + "</instalmentID>\n";
                res += "<amount>" + instalments[i].amount + "</amount>\n";
                res += "<date>" + instalments[i].date + "</date>\n";
                res += "<description>" + instalments[i].description + "</description>\n";
                res += "<paymentId>" + instalments[i].paymentId + "</paymentId>\n";
                res += "</instalment>\n";
            }
            res += "</instalments>\n";
            res += "</resultObj>\n";

            return res;
        }
    }

    public class InstalmentObj
    {
        public long invoiceUID;

        public int instalmentID;

        public decimal amount;

        public DateTime date;

        public string description;

        public string paymentId;
    }

    public class InqueryResultObj
    {
        public InqueryResultObj()
        {
            InstallmentsTransferData = new List<TransferData>();
        }
        public InvoiceInfo InvoiceInfo { get; set; }
        public TransferData PrimaryTransferData { get; set; }
        public List<TransferData> InstallmentsTransferData { get; set; }
        public TransferData PresettlmentTransferData { get; set; }
        public TransferData RefundTransferData { get; set; }
        public TransferData ReversedTransferData { get; set; }


        public string ErrorMessage { get; set; }
    }

    public class InvoiceInfo
    {
        public decimal Amount { get; set; }
        public DateTime? CreationDate { get; set; }
        public decimal DoRefundAmount { get; set; }
        public string InvoiceDate { get; set; }
        public string InvoiceNumber { get; set; }
        public long InvoiceUID { get; set; }
        public string MerchantDepositNumber { get; set; }
        public int MerchantID { get; set; }
        public string MerchantName { get; set; }
        public string MerchantTerminalWebSiteUrl { get; set; }
        public decimal? PayedBankCommissionAmount { get; set; }
        public decimal PrimaryAmount { get; set; }
        public int TerminalID { get; set; }
        public decimal? TotalBankCommissionAmount { get; set; }
        public int? VerificationState { get; set; }
        public string VerificationStateName { get; set; }
        //public string VerificationStateDesc { get; set; }
        //public string FinalStateDesc { get; set; }
    }

    public class TransferData
    {
        public decimal? Amount { get; set; }
        public string Description { get; set; }
        public string DocumentNumber { get; set; }
        public string ErrorDetail { get; set; }
        public int? InstallmentID { get; set; }

        /// <summary>
        /// TransactionReferenceID  when returned to merchant
        /// </summary>
        public long? InvoiceUID { get; set; }
        public string IsPayed { get; set; }
        public string MbsPaymentId { get; set; }
        public string State { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string TransactionNumber { get; set; }
        //public string InvoiceNumber { get; set; }

        /// <summary>
        /// installmentDate
        /// </summary>
        public DateTime InstallmentDate { get; set; }
        public string InstallmentStatus { get; set; }


        //for Presettlement
        public int? PaidInstallmentsCount { get; set; }

        public string CommentTo { get; set; }

        public decimal? IncludedBankcommissionAmount { get; set; }
        public bool IsBankSettled { get; set; }
    }

    #region for deserializing inquery to fill the update list

    [Serializable]
    [XmlRoot("resultObj", Namespace = "", IsNullable = false)]
    public class InvoiceInqueryViewModel
    {
        public string resultMessage { get; set; }
        public bool isSuccess { get; set; }
        public int count { get; set; }

        [XmlArrayItem("invoice", typeof(InqueryInvoiceViewModel))]
        public List<InqueryInvoiceViewModel> invoices { get; set; }

    }

    [XmlType(TypeName = "invoice")]
    public class InqueryInvoiceViewModel
    {
        public long invoiceUID { get; set; }
        public long? invoiceNumber { get; set; }
        public string invoiceDate { get; set; }
        public int terminalID { get; set; }
        public int merchantID { get; set; }
        public string status { get; set; }
        public long amount { get; set; }
        public long? primaryAmount { get; set; }
        public long? totalBankCommissionAmount { get; set; }
        public long? payedBankCommissionAmount { get; set; }

        [XmlArrayItem("installment", typeof(InqueryInstallmentViewModel))]
        public List<InqueryInstallmentViewModel> installments { get; set; }


        public InqueryTransferDataViewModel primaryTransferData { get; set; }
        public InqueryTransferDataViewModel presettlmentTransferData { get; set; }
        public InqueryTransferDataViewModel refundTransferData { get; set; }
        public InqueryTransferDataViewModel reverseTransferData { get; set; }

    }

    [XmlType(TypeName = "installment")]
    public class InqueryInstallmentViewModel
    {
        public int installmentID { get; set; }
        public string date { get; set; }
        public string status { get; set; }
        public string amount { get; set; }
        public string isSuccess { get; set; }

        public string transactionDate { get; set; }
        public string billNumber { get; set; }
        public string transactionNumber { get; set; }
        public string documentNumber { get; set; }
        public string includedBankCommissionAmount { get; set; }
        public string comment { get; set; }
        public string errorDetail { get; set; }
        public string isBankSettled { get; set; }
        public string ModifyAction { get; set; }
        public bool Selected { get; set; }
    }

    [XmlType(TypeName = "InqueryTransferDataViewModel")]
    public class InqueryTransferDataViewModel
    {
        public string isSuccess { get; set; }
        public string transactionDate { get; set; }
        public string billNumber { get; set; }
        public long? amount { get; set; }
        public string transactionNumber { get; set; }
        public string documentNumber { get; set; }
        public string includedBankCommissionAmount { get; set; }
        public string comment { get; set; }
        public string errorDetail { get; set; }

    }

    #endregion

    public class InstallmentDetail
    {
        public string CustomerId { get; set; }
        public string InstallmentAmount { get; set; }
        public string InstallmentID { get; set; }
        public string InvoiceUID { get; set; }
    }

    #region used for invoiceUpdateList deserialization


    [Serializable( )]
    [XmlRoot("InvoiceUpdateList",Namespace ="") ]
    public class InvoiceUpdateList
    {
        public InvoiceActionHeader InvoiceAction { get; set; }
    }
      
    [Serializable]
    public class InvoiceActionHeader
    {
        [XmlAttribute]
        public string InvoiceUID { get; set; }
        [XmlElement("Action")]
        public List<InvoiceAction> InvoiceActions { get; set; }
    }

    [XmlType(TypeName = "Action")]
    public class InvoiceAction
    {
        [XmlAttribute]
        public string Type { get; set; }
        [XmlAttribute]
        public int InstallmentId { get; set; }
        [XmlAttribute]
        public int Amount { get; set; }
        [XmlAttribute]
        public string Date { get; set; }
    }
    #endregion
       
    #region PresettlementXmlSerialization


    [Serializable()]
    [XmlRoot("PreSettlementUpdateList", Namespace = "")]
    public class PreSettlementUpdateList
    {
        [XmlElement("PreSettlementAction")]
        public PreSettlementActionHeader PreSettlementAction { get; set; }
    }

    [Serializable]
    public class PreSettlementActionHeader
    {
        [XmlAttribute("InvoiceUID")]
        public string InvoiceUID { get; set; }
        [XmlElement("Action")]
        public List<PreSettlementAction> PreSettlementActions { get; set; }
    } 

    [XmlType(TypeName = "Action")]
    public class PreSettlementAction
    {
        [XmlAttribute("Type")]
        public string Type { get; set; }
        [XmlAttribute("PreSettlementId")]
        public int PreSettlementId { get; set; }
        [XmlAttribute("Amount")]
        public int Amount { get; set; }
        [XmlAttribute("PaidInstallmentsCount")]
        public int PaidInstallmentsCount { get; set; }
    }
    #endregion

    [Serializable]
    [XmlRoot("resultObj")]
    public class PreSettlementXmlResult
    {
        [XmlArrayItem("PreSettlementInfo",typeof(PreSettlementViewModel))]
        public List<PreSettlementViewModel> PreSettlementList { get; set; }
        public string resultMessage { get; set; }
        public bool isSuccess { get; set; }
    }
}










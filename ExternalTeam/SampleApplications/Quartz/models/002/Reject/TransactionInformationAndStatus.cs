using System.Xml.Serialization;

namespace Quartz.models._002.Reject
{
    [XmlRoot(ElementName = "TxInfAndSts", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class TransactionInformationAndStatus
    {
        /// <summary>
        /// کد یکتای تراکنش مردود شده که توسط پایا تولید می شود
        /// </summary>
        [XmlElement(ElementName = "StsId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string StatusIdentification { get; set; }

        /// <summary>
        /// فیلد شناسه واریز در تراکنش اصلی
        /// InstrId
        /// </summary>
        [XmlElement(ElementName = "OrgnlInstrId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string OriginalInstructionIdentification { get; set; }

        /// <summary>
        /// فیلد کد پیگیری در تراکنش اصلی
        /// EndToEndId
        /// </summary>
        [XmlElement(ElementName = "OrgnlEndToEndId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string OriginalEndToEndIdentification { get; set; }

        /// <summary>
        /// کد تراکنش اصلی
        /// TxId
        /// </summary>
        [XmlElement(ElementName = "OrgnlTxId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string OriginalTransactionIdentification { get; set; }
      
        /// <summary>
        /// کد علت مردود شدن ترانش
        /// </summary>
        [XmlElement(ElementName = "StsRsnInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public StatusReasonInfo StatusReasonInformation { get; set; }

        /// <summary>
        /// مقدار ثابت برابر با:
        /// BMJIIRTHCAS
        /// </summary>
        [XmlElement(ElementName = "InstgAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public TransactionInfoInstructingAgent InstructingAgent { get; set; }
        
        /// <summary>
        /// بیک بانک دریافت کننده فایل 
        /// </summary>
        [XmlElement(ElementName = "InstdAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public TransactionInfoInstructedAgent InstructedAgent { get; set; }

        /// <summary>
        /// اطلاعات تراکنش مردود شده
        /// </summary>
        [XmlElement(ElementName = "OrgnlTxRef", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public OriginalTransactionReference OriginalTransactionReference { get; set; }       
    }

    #region StatusReasonInfo

    [XmlRoot(ElementName = "StsRsnInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class StatusReasonInfo
    {
        [XmlElement(ElementName = "StsRsn", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public StatusReason StatusReason { get; set; }

        /// <summary>
        /// شرح خطا
        /// </summary>
        [XmlElement(ElementName = "AddtlStsRsnInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string AddtlStsRsnInf { get; set; }
    }

    [XmlRoot(ElementName = "StsRsn", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class StatusReason
    {
        [XmlElement(ElementName = "Cd", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string Code { get; set; }
    }

    #endregion

    #region InstructingAgent

    [XmlRoot(ElementName = "InstgAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class TransactionInfoInstructingAgent
    {
        [XmlElement(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public TransactionInfoInstructingAgentFinancialInstitutionIdentification FinancialInstitutionIdentification { get; set; }
    }

    #region TransactionInfoInstructingAgentFinancialInstitutionIdentification

    [XmlRoot(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class TransactionInfoInstructingAgentFinancialInstitutionIdentification
    {
        /// <summary>
        /// مقدار ثابت برابر با:
        /// BMJIIRTHCAS
        /// </summary>
        [XmlElement(ElementName = "BIC", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string BIC { get; set; }
    }

    #endregion

    #endregion

    #region InstructedAgent

    [XmlRoot(ElementName = "InstdAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class TransactionInfoInstructedAgent
    {
        [XmlElement(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public TransactionInfoInstructedAgentFinancialInstitutionIdentification FinancialInstitutionIdentification { get; set; }
    }

    #region TransactionInfoInstructedAgentFinancialInstitutionIdentification

    [XmlRoot(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class TransactionInfoInstructedAgentFinancialInstitutionIdentification
    {        
        /// <summary>
        /// بیک بانک دریافت کننده فایل 
        /// </summary>
        [XmlElement(ElementName = "BIC", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string BIC { get; set; }
    }

    #endregion

    #endregion

    #region OriginalTransactionReference

    [XmlRoot(ElementName = "OrgnlTxRef", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class OriginalTransactionReference
    {
        /// <summary>
        /// مبلغ در تراکنش مردود شده در پایا
        /// </summary>
        [XmlElement(ElementName = "IntrBkSttlmAmt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public InterBankSettlement InterBankSettlement { get; set; }

        /// <summary>
        /// تاریخ
        /// پترن
        /// YYYY-MM-DD
        /// </summary>
        [XmlElement(ElementName = "IntrBkSttlmDt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string InterBankSettlementDate { get; set; }

        /// <summary>
        /// شرح تراکنش مردود شده در پایا
        /// </summary>
        [XmlElement(ElementName = "RmtInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public RemittanceInformation RemittanceInformation { get; set; }

        /// <summary>
        /// اطلاعات بدهکار
        /// </summary>
        [XmlElement(ElementName = "Dbtr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public Debtor Debtor { get; set; }

        /// <summary>
        /// شماره حساب بدهکار در تراکنش مردود شده در پایا
        /// </summary>
        [XmlElement(ElementName = "DbtrAcct", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public DebtorAccount DebtorAccount { get; set; }

        /// <summary>
        /// کد بیک بانک بدهکار در تراکنش مردود شده در پایا
        /// </summary>
        [XmlElement(ElementName = "DbtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public DebtorAgent DebtorAgent { get; set; }

        /// <summary>
        /// کد بیک بانک ذینفع در تراکنش مردود شده در پایا
        /// </summary>
        [XmlElement(ElementName = "CdtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public CreditorAgent CreditorAgent { get; set; }

        /// <summary>
        /// شماره حساب ذینفع در تراکنش مردود شده در پایا
        /// </summary>
        [XmlElement(ElementName = "CdtrAcct", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public CreditorAccount CreditorAccount { get; set; }

        /// <summary>
        /// اطلاعات ذینفع در تراکنش مردود شده در پایا
        /// </summary>
        [XmlElement(ElementName = "Cdtr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public Creditor Creditor { get; set; }             
<<<<<<< HEAD
    }   
    
=======
    }

    #region InterBankSettlement

    [XmlRoot(ElementName = "IntrBkSttlmAmt")]
    public class InterBankSettlement
    {
        [XmlText]
        public string InterBankSettlementAmount { get; set; }

        [XmlAttribute("Ccy")]
        public string InterBankSettlementCcy { get; set; }      
    }
    #endregion

    #region RemittanceInformation

    [XmlRoot(ElementName = "RmtInf")]
    public class RemittanceInformation
    {
        /// <summary>
        /// شرح در تراکنش مردود شده در پایا
        /// </summary>
        [XmlElement(ElementName = "Ustrd")]
        public string Unstructured { get; set; }
    }

    #endregion

>>>>>>> develop
    #region Debtor

    [XmlRoot(ElementName = "Dbtr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class Debtor
    {
        /// <summary>
        /// نام و نام خانوادگی بدهکار در تراکنش مردود شده پایا
        /// </summary>
        [XmlElement(ElementName = "Nm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string DebtorName { get; set; }

        /// <summary>
        /// اطلاعات کد پستی بدهکار در تراکنش مردود شده پایا
        /// </summary>
        [XmlElement(ElementName = "PstlAdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public DebtorPostalAddress PostalAddress { get; set; }

        /// <summary>
        /// اطلاعات بدهکار شامل کدملی و کد شعبه بدهکار
        /// </summary>
        [XmlElement(ElementName = "Id")]
        public DebtorId DebtorId { get; set; }
    }

    #region DebtorPostalAddress

    [XmlRoot(ElementName = "PstlAdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class DebtorPostalAddress
    {
        /// <summary>
        /// کدپستی بدهکار در تراکنش مردود شده پایا
        /// </summary>
        [XmlElement(ElementName = "AdrLine", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string DebtorAddressLine { get; set; }

        /// <summary>
        /// کد کشور با مقدار ثابت
        /// IR
        /// </summary>
        [XmlElement(ElementName = "Ctry", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string DebtorCountry { get; set; }
    }

    #endregion

    #region DebtorId

    [XmlRoot(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class DebtorId
    {
        /// <summary>
        /// اطلاعات بدهکار شامل کدملی و کد شعبه بدهکار
        /// </summary>
        [XmlElement(ElementName = "PrvtId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public DebtorPrvtId PrvtId { get; set; }
    }

    [XmlRoot(ElementName = "PrvtId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class DebtorPrvtId
    {
        /// <summary>
        /// اطلاعات بدهکار شامل کدملی و کد شعبه بدهکار
        /// </summary>
        [XmlElement(ElementName = "OthrId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public DebtorOtherId OthrId { get; set; }
    }

    [XmlRoot(ElementName = "OthrId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class DebtorOtherId
    {
        /// <summary>
        /// کدملی - کدشهاب بدهکار در تراکنش مردود شده پایا
        /// </summary>
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string DebtorId { get; set; }

        /// <summary>
        /// کد شعبه بدهکار کد درگاه و نوع دستور پرداخت در تراکنش مردود شده در پایا
        /// </summary>
        [XmlElement(ElementName = "IdTp", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string DebtorIdType { get; set; }
    }

    #endregion

    #endregion

    #region DbtrAcct

    [XmlRoot(ElementName = "DbtrAcct", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class DebtorAccount
    {
        /// <summary>
        /// شماره شبا بدهکار
        /// </summary>
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public DebtorAccountId Id { get; set; }
    }

    [XmlRoot(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class DebtorAccountId
    {
        /// <summary>
        /// شماره شبا بدهکار در تراکنش مردود شده در پایا
        /// </summary>
        [XmlElement(ElementName = "IBAN", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string DebtorAccountIBAN { get; set; }
    }

    #endregion

    #region DbtrAgt

    [XmlRoot(ElementName = "DbtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class DebtorAgent
    {
        /// <summary>
        /// کد بیک بانک بدهکار در تراکنش مردود شده پایا
        /// </summary>
        [XmlElement(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public DebtorFinInstnId FinInstnId { get; set; }
    }

    [XmlRoot(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class DebtorFinInstnId
    {
        /// <summary>
        /// کد بیک بانک بدهکار در تراکنش مردود شده پایا
        /// </summary>
        [XmlElement(ElementName = "BIC", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string DebtorAgentBIC { get; set; }
    }

    #endregion

    #region CreditorAccount

    [XmlRoot(ElementName = "CdtrAcct", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class CreditorAccount
    {
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public CreditorAccountId Id { get; set; }
    }

    [XmlRoot(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class CreditorAccountId
    {
        [XmlElement(ElementName = "IBAN", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string CreditorAccountIBAN { get; set; }
    }

    #endregion

    #region CreditorAgent

    [XmlRoot(ElementName = "CdtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class CreditorAgent
    {
        [XmlElement(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public CreditorFinInstnId FinInstnId { get; set; }
    }

    [XmlRoot(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class CreditorFinInstnId
    {
        [XmlElement(ElementName = "BIC", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string CreditorAgentBIC { get; set; }
    }

    #endregion

    #region Creditor

    [XmlRoot(ElementName = "Cdtr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class Creditor
    {
        /// <summary>
        /// نام و نام خانوادگی ذینفع
        /// </summary>
        [XmlElement(ElementName = "Nm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string CreditorName { get; set; }

        /// <summary>
        /// کدپستی ذینفع
        /// </summary>
        [XmlElement(ElementName = "PstlAdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public CreditorPostalAddress PostalAddress { get; set; }

        /// <summary>
        /// اطلاعات کدملی و کد شعبه ذینفع در تراکنش مردود شده در پایا
        /// </summary>
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public CreditorId CreditorId { get; set; }
    }

    [XmlRoot(ElementName = "PstlAdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class CreditorPostalAddress
    {
        /// <summary>
        /// گدپستی ذینفع
        /// </summary>
        [XmlElement(ElementName = "AdrLine", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string CreditorAddressLine { get; set; }

        /// <summary>
        /// مقدار ثابت برابر با 
        /// IR
        /// </summary>
        [XmlElement(ElementName = "Ctry", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string CreditorCountry { get; set; }
    }

    #region CreditorId

    [XmlRoot(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class CreditorId
    {
        /// <summary>
        /// اطلاعات کدملی و کد شعبه ذینفع
        /// </summary>
        [XmlElement(ElementName = "PrvtId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public CreditorPrvtId PrvtId { get; set; }
    }

    [XmlRoot(ElementName = "PrvtId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class CreditorPrvtId
    {
        /// <summary>
        /// اطلاعات کدملی و کد شعبه ذینفع
        /// </summary>
        [XmlElement(ElementName = "OthrId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public CreditorOtherId OthrId { get; set; }
    }

    [XmlRoot(ElementName = "OthrId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class CreditorOtherId
    {
        /// <summary>
        /// کدملی  یا کد شهاب ذینفع
        /// </summary>
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string CreditorId { get; set; }

        /// <summary>
        /// کدشعبه بانک ذینفع
        /// </summary>
        [XmlElement(ElementName = "IdTp", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string CreditorIdType { get; set; }
    }

    #endregion

    #endregion

    #endregion
}

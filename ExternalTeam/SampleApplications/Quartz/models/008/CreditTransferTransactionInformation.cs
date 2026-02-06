using System.Xml.Serialization;

namespace Quartz.models._008
{
    [XmlRoot(ElementName = "CdtTrfTxInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class CreditTransferTransactionInformation
    {
        /// <summary>
        /// شناسایی پرداخت
        /// </summary>
        [XmlElement(ElementName = "PmtId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public PaymentIdentification PaymentIdentification { get; set; }

        /// <summary>
        /// مبلغ واریز مستقیم به ریال و حداکثر مبلغ مجاز 999.999.999.999.999.999 میباشد.
        /// </summary>
        [XmlElement(ElementName = "IntrBkSttlmAmt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public InterBankSettlement InterBankSettlementAmount { get; set; }

        /// <summary>
        /// مقدار این فیلد ثابت بوده و برابر 
        /// SLEV
        /// </summary>
        [XmlElement(ElementName = "ChrgBr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public string ChargeBearer { get; set; }

        /// <summary>
        /// بدهکار
        /// </summary>
        [XmlElement(ElementName = "Dbtr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public Debtor Debtor { get; set; }

        /// <summary>
        /// شماره شبا بدهکار
        /// </summary>
        [XmlElement(ElementName = "DbtrAcct", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public DebtorAccount DebtorAccount { get; set; }

        /// <summary>
        /// مشخصات بانک بدهکار
        /// </summary>
        [XmlElement(ElementName = "DbtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public DebtorAgent DebtorAgent { get; set; }

        /// <summary>
        /// مشخصات بانک ذینفع
        /// </summary>
        [XmlElement(ElementName = "CdtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public CreditorAgent CreditorAgent { get; set; }

        /// <summary>
        /// ذینفع
        /// </summary>
        [XmlElement(ElementName = "Cdtr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public Creditor Creditor { get; set; }

        /// <summary>
        /// شماره شبا ذینفع
        /// </summary>
        [XmlElement(ElementName = "CdtrAcct", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public CreditorAccount CreditorAccount { get; set; }

        /// <summary>
        /// شرح تراکنش
        /// </summary>
        [XmlElement(ElementName = "RmtInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public RemittanceInformation RemittanceInformation { get; set; }      
    }

    #region PaymentIdentification

    [XmlRoot(ElementName = "PmtId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class PaymentIdentification
    {
        /// <summary>
        /// شناسه واریز
        /// </summary>
        [XmlElement(ElementName = "InstrId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public string InstructionIdentification { get; set; }

        /// <summary>
        /// شماره پیگیری
        /// پترن:
        ///هشت رقم شمارنده + دو عدد کد سامانه پایا + سه رقم کد بانک + هشت رقم تاریخ
        /// </summary>
        [XmlElement(ElementName = "EndToEndId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public string EndToEndIdentification { get; set; }

        /// <summary>
        /// CT:
        /// در حالت ارسال این فیلد حاوی شناسه پیام میباشد که میبایست توسط بانک بدهکار تعیین شود. این شناسه باید به صورتی تولید شود که در بین تمام پیام های فرستاده شده، یکتا باشد
        /// پترن:
        /// BicBank+YYYYMMDD + شماره سریال عددی چهار رقمی + شماره سیکل یک رقم
        /// نمونه :
        /// MELI139412228266320.CT00001
        /// ICT:
        /// شناسه تراکنش که توسط بانک بدهکار تولید میشود
        /// </summary>
        [XmlElement(ElementName = "TxId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public string TransactionIdentification { get; set; }      
    }

    #endregion

    #region InterBankSettlement

    [XmlRoot(ElementName = "IntrBkSttlmAmt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class InterBankSettlement
    {
        /// <summary>
        /// واحد برابر با 
        /// IRR
        /// </summary>
        [XmlAttribute(AttributeName = "Ccy")]
        public string Ccy { get; set; }

        /// <summary>
        /// مبلغ واریز مستقیم به ریال و حداکثر مبلغ مجاز 999.999.999.999.999.999 میباشد.
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }

    #endregion

    #region Debtor

    [XmlRoot(ElementName = "Dbtr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class Debtor
    {
        /// <summary>
        /// نام و نام خانوادگی بدهکار
        /// حداکثر هفتاد کاراکتر
        /// </summary>
        [XmlElement(ElementName = "Nm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public string Name { get; set; }

        /// <summary>
        /// آدرس بدهکار
        /// </summary>
        [XmlElement(ElementName = "PstlAdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public DebtorPostalAddress PostalAddress { get; set; }

        /// <summary>
        /// کدملی یا کد شهاب بدهکار
        /// </summary>
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public DebtorIdentification Identification { get; set; }
    }

    #region DebtorPostalAddress

    [XmlRoot(ElementName = "PstlAdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class DebtorPostalAddress
    {
        /// <summary>
        /// کدپستی بدهکار
        /// نمونه:
        /// 1318985511
        /// </summary>
        [XmlElement(ElementName = "AdrLine", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public string AddressLine { get; set; }

        /// <summary>
        /// مقدار ثابت برابر با
        /// IR
        /// </summary>
        [XmlElement(ElementName = "Ctry", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public string Country { get; set; }
    }

    #endregion

    #region DebtorIdentification

    [XmlRoot(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class DebtorIdentification
    {
        /// <summary>
        /// کدملی یا کد شهاب بدهکار
        /// </summary>
        [XmlElement(ElementName = "PrvtId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public DebtorPrivateIdentification PrivateIdentification { get; set; }       
    }

    #region DebtorPrivateIdentification

    [XmlRoot(ElementName = "PrvtId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class DebtorPrivateIdentification
    {
        /// <summary>
        /// کدملی یا کد شهاب بدهکار
        /// </summary>
        [XmlElement(ElementName = "OthrId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public DebtorGenericIdentification GenericIdentification { get; set; }
    }

    #region DebtorGenericIdentification

    [XmlRoot(ElementName = "OthrId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class DebtorGenericIdentification
    {
        /// <summary>
        /// کدملی یا کد شهاب بدهکار
        /// نمونه:
        /// 0076721101-1000000076721101
        /// </summary>
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public string Id { get; set; }

        /// <summary>
        /// کدشعبه بانک بدهکار 
        /// کد درگاه و نوع دستور پرداخت
        /// پترن:
        /// BXXXXXXX-PZZ-TY
        /// یک کاراکتر نوع دستور پرداخت+دو کاراکتر درج کد درگاه+هفت کاراکتر درج کد شعبه 
        /// نمونه:
        /// B1234567-P01-T1
        /// </summary>
        [XmlElement(ElementName = "IdTp", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public string IdType { get; set; }
    }

    #endregion

    #endregion

    #endregion

    #endregion

    #region DebtorAccount

    [XmlRoot(ElementName = "DbtrAcct", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class DebtorAccount
    {
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public DebtorAccountInstitutionIdentification Id { get; set; }
    }

    #region DebtorAccountInstitutionIdentification

    [XmlRoot(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class DebtorAccountInstitutionIdentification
    {
        /// <summary>
        /// شماره شبا بدهکار
        /// بیست و شش کاراکتر
        /// </summary>
        [XmlElement(ElementName = "IBAN", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public string IBAN { get; set; }        
    }

    #endregion

    #endregion

    #region DebtorAgent

    [XmlRoot(ElementName = "DbtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class DebtorAgent
    {
        [XmlElement(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public DebtorAgentFinancialInstitutionIdentification FinancialInstitutionIdentification { get; set; }
    }

    #region DebtorAgentFinancialInstitutionIdentification

    [XmlRoot(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class DebtorAgentFinancialInstitutionIdentification
    {
        /// <summary>
        /// کد بانک بدهکار
        /// یازده کاراکتر
        /// نمونه:
        /// MELIIRTHXXX
        /// </summary>
        [XmlElement(ElementName = "BIC", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public string BIC { get; set; }
    }

    #endregion

    #endregion

    #region CreditorAgent

    [XmlRoot(ElementName = "CdtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class CreditorAgent
    {
        [XmlElement(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public CreditorAgentFinancialInstitutionIdentification FinancialInstitutionIdentification { get; set; }
    }

    #region CreditorAgentFinancialInstitutionIdentification

    [XmlRoot(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class CreditorAgentFinancialInstitutionIdentification
    {
        /// <summary>
        /// کد بانک ذینفع
        /// یازده کاراکتر
        /// BSIRIRTHXXX
        /// </summary>
        [XmlElement(ElementName = "BIC", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public string BIC { get; set; }
    }

    #endregion

    #endregion

    #region Creditor

    [XmlRoot(ElementName = "Cdtr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class Creditor
    {
        /// <summary>
        /// نام و نام خانوادگی ذینفع
        /// حداکثر هفتاد کاراکتر
        /// </summary>
        [XmlElement(ElementName = "Nm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public string Name { get; set; }

        /// <summary>
        /// آدرس ذینفع
        /// </summary>
        [XmlElement(ElementName = "PstlAdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public CreditorPostalAddress PostalAddress { get; set; }

        /// <summary>
        /// کد ملی ذینفع
        /// </summary>
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public CreditorIdentification Identification { get; set; }
    }

    #region CreditorPostalAddress

    [XmlRoot(ElementName = "PstlAdr")]
    public class CreditorPostalAddress
    {
        /// <summary>
        /// کدپستی ذینفع
        /// </summary>
        [XmlElement(ElementName = "AdrLine")]
        public string AddressLine { get; set; }

        /// <summary>
        /// کد کشور ذینفع
        /// مقدار ثابت برابر با
        /// IR
        /// </summary>
        [XmlElement(ElementName = "Ctry")]
        public string Country { get; set; }
    }

    #endregion

    #region CreditorIdentification

    [XmlRoot(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class CreditorIdentification
    {
        [XmlElement(ElementName = "PrvtId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public CreditorPrivateIdentification PrivateIdentification { get; set; }       
    }

    #region CreditorPrivateIdentification

    [XmlRoot(ElementName = "PrvtId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class CreditorPrivateIdentification
    {
        [XmlElement(ElementName = "OthrId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public CreditorGenericIdentification GenericIdentification { get; set; }
    }

    #region CreditorGenericIdentification

    [XmlRoot(ElementName = "OthrId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class CreditorGenericIdentification
    {
        /// <summary>
        /// کدملی یا کد شهاب ذینفع
        /// نمونه:
        /// 0076721101-1000000076721101
        /// </summary>
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public string Id { get; set; }

        /// <summary>
        /// کدشعبه بانک ذینفع 
        /// کد درگاه و نوع دستور پرداخت
        /// پترن:
        /// BXXXXXXX-PZZ-TY
        /// یک کاراکتر نوع دستور پرداخت+دو کاراکتر درج کد درگاه+هفت کاراکتر درج کد شعبه 
        /// نمونه:
        /// B1234567-P01-T1
        /// </summary>
        [XmlElement(ElementName = "IdTp", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public string IdType { get; set; }
    }

    #endregion

    #endregion

    #endregion

    #endregion

    #region CreditorAccount

    [XmlRoot(ElementName = "CdtrAcct", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class CreditorAccount
    {
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public CreditorAccountInstitutionIdentification Id { get; set; }
    }

    #region CreditorAccountInstitutionIdentification

    [XmlRoot(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class CreditorAccountInstitutionIdentification
    {
        /// <summary>
        /// شماره شبا بدهکار
        /// بیست و شش کاراکتر
        /// </summary>
        [XmlElement(ElementName = "IBAN")]
        public string IBAN { get; set; }
    }

    #endregion
   
    #endregion  

    #region RemittanceInformation

    [XmlRoot(ElementName = "RmtInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class RemittanceInformation
    {
        /// <summary>
        /// شرح تراکنش 
        /// چهار کاراکتر شامل:
        /// POSA - IOSP - HIPA - HIPA - HIPA - DRPA - RTAP - MPTP - IMPT - LMAP - CDAP - TCAP - GEAC - LRPA - CCPA - GPAC - CPAC - CPAC - SPAC
        /// </summary>
        [XmlElement(ElementName = "Ustrd", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public string Unstructured { get; set; }
    }

    #endregion
}

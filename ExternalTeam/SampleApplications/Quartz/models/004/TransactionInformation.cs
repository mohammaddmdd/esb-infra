using System.Xml.Serialization;

namespace Quartz.models._004
{
    [XmlRoot(ElementName = "TxInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class TransactionInformation
    {
        /// <summary>
        /// RCT:
        /// شناسه یکتا تراکنش برگشتی
        /// پترن:
        /// BicBank+YYYYMMDD + شماره سریال عددی چهار رقمی + شماره سیکل یک رقم
        /// نمونه:
        /// MEHR1393122510001.RCT-0      
        /// </summary>
        [XmlElement(ElementName = "RtrId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public string ReturnIdentification { get; set; }

        /// <summary>
        /// اطلاعات تولید شده توسط بانک بدهکار
        /// </summary>
        [XmlElement(ElementName = "OrgnlGrpInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public OriginalGroupInformation OriginalGroupInformation { get; set; }

        /// <summary>
        /// شناسه واریز تراکنش مربوطه در فایل پرداخت
        /// اختیاری و حداکثر سی و پنج کاراکتر
        /// </summary>
        [XmlElement(ElementName = "OrgnlInstrId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public string OriginalInstructionIdentification { get; set; }

        /// <summary>
        /// فیلد کد پیگیری در تراکنش پرداخت 
        /// اجباری و حداکثر سی و پنج کاراکتر
        /// </summary>
        [XmlElement(ElementName = "OrgnlEndToEndId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public string OriginalEndToEndIdentification { get; set; }

        /// <summary>
        /// کد تراکنش فایل اصلی
        /// اجباری و حداکثر سی و پنج کاراکتر
        /// </summary>
        [XmlElement(ElementName = "OrgnlTxId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public string OriginalTransactionIdentification { get; set; }

        /// <summary>
        /// مبلغ واریز مستقیم به ریال و اجباری
        /// </summary>
        [XmlElement(ElementName = "OrgnlIntrBkSttlmAmt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public OriginalInterbankSettlementAmount OriginalInterbankSettlementAmount { get; set; }

        /// <summary>
        /// مبلغ واریز مستقیم به ریال و اجباری
        /// </summary>
        [XmlElement(ElementName = "RtrdIntrBkSttlmAmt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public ReturnedInterbankSettlementAmount ReturnedInterbankSettlementAmount { get; set; }

        /// <summary>
        /// اطلاعات علت بازگشت پرداخت
        /// </summary>
        [XmlElement(ElementName = "RtrRsnInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public ReturnReasonInformation ReturnReasonInformation { get; set; }

        /// <summary>
        ///  اطلاعات تراکنش پرداخت
        /// </summary>
        [XmlElement(ElementName = "OrgnlTxRef", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public OriginalTransactionReference OriginalTransactionReference { get; set; }      
    }

    #region OriginalGroupInformation

    [XmlRoot(ElementName = "OrgnlGrpInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class OriginalGroupInformation
    {
        /// <summary>
        /// حاول فیلد شناسه تراکنش بانک بدهکار
        /// </summary>
        [XmlElement(ElementName = "OrgnlMsgId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public string OriginalMessageIdentification { get; set; }

        /// <summary>
        /// استاندارد تراکنشی که قصد برگشت دادن آن را داریم قرار میگیرد در اینجا همیشه مقدار ثابت زیر است
        /// pacs.008.001.01
        /// </summary>
        [XmlElement(ElementName = "OrgnlMsgNmId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public string OriginalMessageNameIdentification { get; set; }       
    }

    #endregion

    #region OriginalInterbankSettlementAmount

    [XmlRoot(ElementName = "OrgnlIntrBkSttlmAmt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class OriginalInterbankSettlementAmount
    {
        /// <summary>
        /// واحد برابر با 
        /// IRR
        /// </summary>
        [XmlAttribute(AttributeName = "Ccy")]
        public string Ccy { get; set; }
        
        /// <summary>
        /// مبلغ واریزی مستقیم
        /// </summary>
        [XmlText]
        public string Text { get; set; }       
    }

    #endregion

    #region ReturnedInterbankSettlementAmount

    [XmlRoot(ElementName = "RtrdIntrBkSttlmAmt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class ReturnedInterbankSettlementAmount
    {
        /// <summary>
        /// واحد برابر با 
        /// IRR
        /// </summary>
        [XmlAttribute(AttributeName = "Ccy")]
        public string Ccy { get; set; }

        /// <summary>
        /// مبلغ واریزی مستقیم
        /// </summary>
        [XmlText]
        public string Text { get; set; }       
    }

    #endregion

    #region ReturnReasonInformation

    [XmlRoot(ElementName = "RtrRsnInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class ReturnReasonInformation
    {
        [XmlElement(ElementName = "RtrOrgtr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public ReturnOriginator ReturnOriginator { get; set; }

        [XmlElement(ElementName = "RtrRsn", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public ReturnReason ReturnReason { get; set; }     
    }

    #region ReturnOriginator

    [XmlRoot(ElementName = "RtrOrgtr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class ReturnOriginator
    {
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public ReturnOriginatorIdentification Id { get; set; }
    }

    #region ReturnOriginatorIdentification

    [XmlRoot(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class ReturnOriginatorIdentification
    {
        [XmlElement(ElementName = "OrgId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public ReturnOriginatorOrganizationIdentification OrganizationIdentification { get; set; }      
    }

    #region ReturnOriginatorOrganizationIdentification

    [XmlRoot(ElementName = "OrgId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class ReturnOriginatorOrganizationIdentification
    {
        /// <summary>
        /// کد بیک بانک بستانکار
        /// اجباری و یازده کاراکتر
        /// </summary>
        [XmlElement(ElementName = "BIC", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public string BIC { get; set; }
    }

    #endregion

    #endregion

    #endregion

    #region ReturnReason

    [XmlRoot(ElementName = "RtrRsn")]
    public class ReturnReason
    {
        [XmlElement(ElementName = "Prtry")]
        public string Proprietary { get; set; }

        [XmlElement(ElementName = "Cd")]
        public string Code { get; set; }
    }

    #endregion

    #endregion

    #region OriginalTransactionReference

    [XmlRoot(ElementName = "OrgnlTxRef", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class OriginalTransactionReference
    {
        /// <summary>
        /// تاریخ انتقال مطابق فایل پرداخت
        /// پترن:
        /// YYYY-MM-DD
        /// </summary>
        [XmlElement(ElementName = "IntrBkSttlmDt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public string InterbankSettlementDate { get; set; }

        /// <summary>
        /// مقدار این فیلد ثابت بوده و برابر 
        /// CLRG
        /// </summary>
        [XmlElement(ElementName = "SttlmInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public SettlementInformationOriginalTransaction SettlementInformation { get; set; }

        /// <summary>
        /// مقدار ثابت
        /// SEPA
        /// </summary>
        [XmlElement(ElementName = "PmtTpInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public PaymentTypeInformation PaymentTypeInformation { get; set; }

        /// <summary>
        /// اطلاعات بدهکار در تراکنش پرداخت
        /// </summary>
        [XmlElement(ElementName = "Dbtr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public Debtor Debtor { get; set; }

        /// <summary>
        /// اطلاعات حساب بدهکار در تراکنش پرداخت
        /// </summary>
        [XmlElement(ElementName = "DbtrAcct", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public DebtorAccount DebtorAccount { get; set; }

        /// <summary>
        /// اطلاعات بیک بانک بدهکار
        /// </summary>
        [XmlElement(ElementName = "DbtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public DebtorAgent DebtorAgent { get; set; }

        /// <summary>
        /// اطلاعات بیک بانک ذینفع
        /// </summary>
        [XmlElement(ElementName = "CdtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public CreditorAgent CreditorAgent { get; set; }

        /// <summary>
        /// اطلاعات ذینفع در تراکنش پرداخت
        /// </summary>
        [XmlElement(ElementName = "Cdtr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public Creditor Creditor { get; set; }

        /// <summary>
        /// اطلاعات حساب ذینفع در تراکنش پرداخت
        /// </summary>
        [XmlElement(ElementName = "CdtrAcct", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public CreditorAccount CreditorAccount { get; set; }                   
      
    }

    #region SettlementInformationOriginalTransaction

    [XmlRoot(ElementName = "SttlmInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class SettlementInformationOriginalTransaction
    {
        /// <summary>
        /// مقدار ثابت برابر با:
        /// CLRG
        /// </summary>
        [XmlElement(ElementName = "SttlmMtd", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public string SettlementMethod { get; set; }
    }

    #endregion

    #region PaymentTypeInformation

    [XmlRoot(ElementName = "PmtTpInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class PaymentTypeInformation
    {
        /// <summary>
        /// مقدار ثابت
        /// </summary>
        [XmlElement(ElementName = "SvcLvl", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public ServiceLevel ServiceLevel { get; set; }        
    }

    #region ServiceLevel

    [XmlRoot(ElementName = "SvcLvl", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class ServiceLevel
    {
        /// <summary>
        /// مقدار ثابت برابر با:
        /// SEPA
        /// </summary>
        [XmlElement(ElementName = "Cd", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public string Code { get; set; }        
    }

    #endregion

    #endregion

    #region Debtor

    [XmlRoot(ElementName = "Dbtr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class Debtor
    {
        /// <summary>
        /// نام و نام خانوادگی بدهکار در تراکنش پرداخت
        /// اجباری و حداکثر 70 کاراکتر
        /// </summary>
        [XmlElement(ElementName = "Nm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public string Name { get; set; }

        /// <summary>
        /// کد پستی بدهکار در تراکنش پرداخت
        /// </summary>
        [XmlElement(ElementName = "PstlAdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public DebtorPostalAddress PostalAddress { get; set; }

        /// <summary>
        /// اطلاعات بدهکار در تراکنش پرداخت
        /// </summary>
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public DebtorIdentification Id { get; set; }      
    }

    #region PostalAddress

    [XmlRoot(ElementName = "PstlAdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class DebtorPostalAddress
    {
        /// <summary>
        /// کدپستی بدهکار در تراکنش پرداخت
        /// </summary>
        [XmlElement(ElementName = "AdrLine", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public string AddressLine { get; set; }

        /// <summary>
        /// مقدار ثابت برابر با:
        /// IR
        /// </summary>
        [XmlElement(ElementName = "Ctry", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public string Country { get; set; }        
    }

    #endregion

    #region DebtorIdentification

    [XmlRoot(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class DebtorIdentification
    {
        /// <summary>
        /// اطلاعات بدهکار در تراکنش پرداخت
        /// </summary>
        [XmlElement(ElementName = "PrvtId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public DebtorPrivateIdentification PrivateIdentification { get; set; }      
    }

    #region PrivateIdentification

    [XmlRoot(ElementName = "PrvtId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class DebtorPrivateIdentification
    {
        /// <summary>
        /// اطلاعات بدهکار در تراکنش پرداخت
        /// </summary>
        [XmlElement(ElementName = "OthrId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public DebtorGenericIdentification GenericIdentification { get; set; }      
    }

    #region GenericIdentification

    [XmlRoot(ElementName = "OthrId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class DebtorGenericIdentification
    {
        /// <summary>
        /// کدملی یا کدشهاب بدهکار در تراکنش پرداخت
        /// </summary>
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public string Id { get; set; }

        /// <summary>
        ///  کد شعبه بانک بدهکار و کد درگاه و نوع دستور پرداخت در تراکنش پرداخت
        /// </summary>
        [XmlElement(ElementName = "IdTp", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public string IdTp { get; set; }
    }

    #endregion

    #endregion

    #endregion

    #endregion

    #region DebtorAccount

    [XmlRoot(ElementName = "DbtrAcct", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class DebtorAccount
    {
        /// <summary>
        /// شماره شبا بدهکار
        /// </summary>
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public DebtorAccountIdentification Id { get; set; }
    }

    #region DebtorAccountIdentification

    [XmlRoot(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class DebtorAccountIdentification
    {
        /// <summary>
        /// شماره شبا بدهکار
        /// بیست و شش کاراکتر
        /// </summary>
        [XmlElement(ElementName = "IBAN", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public string IBAN { get; set; }
    }

    #endregion

    #endregion

    #region DebtorAgent

    [XmlRoot(ElementName = "DbtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class DebtorAgent
    {
        /// <summary>
        /// اطلاعات بیک بانک بدهکار
        /// </summary>
        [XmlElement(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public DebtorAgentFinancialInstitutionIdentification FinancialInstitutionIdentification { get; set; }
    }

    #region DebtorAgentFinancialInstitutionIdentification

    [XmlRoot(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class DebtorAgentFinancialInstitutionIdentification
    {
        /// <summary>
        /// اطلاعات بیک بانک بدهکار
        /// </summary>
        [XmlElement(ElementName = "BIC", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public string BIC { get; set; }
    }

    #endregion

    #endregion

    #region CreditorAgent

    [XmlRoot(ElementName = "CdtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class CreditorAgent
    {
        /// <summary>
        /// بیک کد بانک ذینفع
        /// </summary>
        [XmlElement(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public CreditorAgentFinancialInstitutionIdentification FinancialInstitutionIdentification { get; set; }
    }

    #region CreditorAgentFinancialInstitutionIdentification

    [XmlRoot(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class CreditorAgentFinancialInstitutionIdentification
    {
        /// <summary>
        /// بیک کد بانک ذینفع
        /// </summary>
        [XmlElement(ElementName = "BIC", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public string BIC { get; set; }
    }

    #endregion

    #endregion

    #region Creditor

    [XmlRoot(ElementName = "Cdtr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class Creditor
    {
        /// <summary>
        /// نام و نام خانوادگی ذینفع در تراکنش پرداخت
        /// حداکثر هفتاد کاراکتر
        /// </summary>
        [XmlElement(ElementName = "Nm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public string Name { get; set; }

        /// <summary>
        /// کدپستی دینفع در تراکنش پرداخت
        /// </summary>
        [XmlElement(ElementName = "PstlAdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public CreditorPostalAddress PostalAddress { get; set; }

        /// <summary>
        /// اطلاعات ذینفع در تراکنش پرداخت
        /// </summary>
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public CreditorIdentification Id { get; set; }
    }

    #region PostalAddress

    [XmlRoot(ElementName = "PstlAdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class CreditorPostalAddress
    {
        /// <summary>
        /// کدپستی ذینفع در تراکنش پرداخت
        /// </summary>
        [XmlElement(ElementName = "AdrLine", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public string AddressLine { get; set; }

        /// <summary>
        /// مقدار ثابت برابر با:
        /// IR
        /// </summary>
        [XmlElement(ElementName = "Ctry", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public string Country { get; set; }   
    }

    #endregion

    #region CreditorIdentification

    [XmlRoot(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class CreditorIdentification
    {
        /// <summary>
        /// اطلاعات ذینفع در تراکنش پرداخت
        /// </summary>
        [XmlElement(ElementName = "PrvtId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public CreditorPrivateIdentification PrivateIdentification { get; set; }     
    }

    #region CreditorPrivateIdentification

    [XmlRoot(ElementName = "PrvtId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class CreditorPrivateIdentification
    {
        /// <summary>
        /// اطلاعات ذینفع در تراکنش پرداخت
        /// </summary>
        [XmlElement(ElementName = "OthrId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public CreditorGenericIdentification GenericIdentification { get; set; }      
    }

    #region CreditorGenericIdentification

    [XmlRoot(ElementName = "OthrId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class CreditorGenericIdentification
    {
        /// <summary>
        /// کدملی یا کدشهاب ذینفع در تراکنش پرداخت
        /// </summary>
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public string Id { get; set; }

        /// <summary>
        /// کد شعبه بانک ذینفع، کدر درگاه و نوع دستور پرداخت در تراکنش پرداخت
        /// </summary>
        [XmlElement(ElementName = "IdTp", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public string IdType { get; set; }
    }

    #endregion

    #endregion

    #endregion

    #endregion

    #region CreditorAccount

    [XmlRoot(ElementName = "CdtrAcct", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class CreditorAccount
    {
        /// <summary>
        /// اطلاعات حساب ذینفع
        /// </summary>
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public CreditorAccountIdentification Id { get; set; }      
    }

    #region CreditorAccountIdentification

    [XmlRoot(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class CreditorAccountIdentification
    {
        /// <summary>
        /// شماره شبا ذینفع در تراکنش پرداخت
        /// </summary>
        [XmlElement(ElementName = "IBAN", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public string IBAN { get; set; }        
    }

    #endregion

    #endregion

    #endregion
}

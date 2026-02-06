using System.Xml.Serialization;

namespace Core.Paya.Shared.FtpFileModels.Pacs008
{
    [XmlRoot(ElementName = "GrpHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class GroupHeader
    {
        /// <summary>
        /// RCT:
        /// در حالت ارسال این فیلد حاوی شناسه پیام میباشد که میبایست توسط بانک بدهکار تعیین شود. این شناسه باید به صورتی تولید شود که در بین تمام پیام های فرستاده شده، یکتا باشد
        /// پترن:
        /// BicBank+YYYYMMDD + شماره سریال عددی چهار رقمی + شماره سیکل یک رقم
        /// نمونه:
        /// MELI139412228266320.CT
        /// IRCT:
        /// این فیلد توسط سامانه پایا تولید میگردد و بین تمام فایلهای دریافتی از پایا در یک روز مشخص یکتا میباشد
        /// </summary>
        [XmlElement(ElementName = "MsgId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public string MessageIdentification { get; set; }

        /// <summary>
        /// تاریخ و زمان ایجاد فایل توسط بانک بدهکار. تاریخ به فرمت تاریخ هجری شمسی می باشد
        /// پترن:
        /// YYYY-MM-DDThh:mm:ss
        /// </summary>
        [XmlElement(ElementName = "CreDtTm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public string CreationDateTime { get; set; }

        /// <summary>
        /// برابر با تعداد کل تراکنش های سند میباشد. حداکثر صد هزار تراکنش
        /// </summary>
        [XmlElement(ElementName = "NbOfTxs", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public string NumberOfTransactions { get; set; }

        /// <summary>
        /// مجموع کل مبالغ تراکنش های سند حداکثر مبلغ مجاز 999.999.999.999.999.999 میباشد.
        /// </summary>
        [XmlElement(ElementName = "TtlIntrBkSttlmAmt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public TotalInterBankSettlement TotalInterBankSettlement { get; set; }

        /// <summary>
        /// تاریخ تسویه واریز مستقیم می باشد. تاریخ به فرمت تاریخ هجری شمسی می باشد بایستی مطابق با تاریخ روز جاری سیستم باشد
        /// پترن:
        /// YYYY-MM-DD
        /// </summary>
        [XmlElement(ElementName = "IntrBkSttlmDt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public string InterBankSettlementDate { get; set; }

        /// <summary>
        /// مقدار این فیلد ثابت بوده و برابر 
        /// CLRG
        /// </summary>
        [XmlElement(ElementName = "SttlmInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public SettlementInformation SettlementInformation { get; set; }

        /// <summary>
        /// مقدار این فیلد ثابت بوده و برابر 
        /// SEPA
        /// </summary>
        [XmlElement(ElementName = "PmtTpInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public PaymentTypeInformation PaymentTypeInformation { get; set; }
    }

    #region TotalInterBankSettlement

    [XmlRoot(ElementName = "TtlIntrBkSttlmAmt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class TotalInterBankSettlement
    {
        /// <summary>
        /// واحد برابر با 
        /// IRR
        /// </summary>
        [XmlAttribute(AttributeName = "Ccy")]
        public string Ccy { get; set; }

        /// <summary>
        /// مجموع مبلغ تراکنش
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }

    #endregion

    #region SettlementInformation

    [XmlRoot(ElementName = "SttlmInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class SettlementInformation
    {
        /// <summary>
        /// مقدار ثابت برابر با:
        /// CLRG
        /// </summary>
        [XmlElement(ElementName = "SttlmMtd", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public string SettlementMethod { get; set; }
    }

    #endregion

    #region PaymentTypeInformation

    [XmlRoot(ElementName = "PmtTpInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class PaymentTypeInformation
    {
        /// <summary>
        /// مثدار ثابت
        /// </summary>
        [XmlElement(ElementName = "SvcLvl", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public ServiceLevel ServiceLevel { get; set; }
    }

    #region ServiceLevel

    [XmlRoot(ElementName = "SvcLvl", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class ServiceLevel
    {
        /// <summary>
        /// مقدار ثابت برابر با:
        /// SEPA
        /// </summary>
        [XmlElement(ElementName = "Cd", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public string Code { get; set; }
    }

    #endregion

    #endregion
}

using System.Xml.Serialization;

namespace Core.Paya.Shared.FtpFileModels.STMT
{
    [XmlRoot(ElementName = "GrpHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class GroupHeader
    {
        /// <summary>
        /// شناسه فایل که در بین تمام فایل ها صورتحساب در یک تاریخ مشخص یکتا می باشد
        /// </summary>
        [XmlElement(ElementName = "MsgId", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public string MessageIdentification { get; set; }

        /// <summary>
        /// تاریخ و زمان ایجاد فایل توسط بانک بدهکار. تاریخ به فرمت تاریخ هجری شمسی می باشد
        /// پترن:
        /// YYYY-MM-DDThh:mm:ss
        /// </summary>
        [XmlElement(ElementName = "CreDtTm", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public string CreationDateTime { get; set; }

        /// <summary>
        /// شماره سریال فایل صورتحساب در هر چرخه اگر تغداد تراکنش ها زیاد باشد فایل صورتحساب به چند فایل تقسیم می شود 
        /// </summary>
        [XmlElement(ElementName = "MsgPgntn", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public MessagePagination MessagePagination { get; set; }

        /// <summary>
        /// تاریخ روزکاری و شماره سیکل تسویه در روز کاری 
        /// تاریخ هجری شمسی
        /// پترن:
        /// YYYY-MM-DD. nn
        /// nn شماره سیکل
        /// </summary>
        [XmlElement(ElementName = "AddtlInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public string AdditionalInformation { get; set; }
    }

    [XmlRoot(ElementName = "MsgPgntn", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class MessagePagination
    {
        [XmlElement(ElementName = "PgNb", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public string PageNumber { get; set; }

        /// <summary>
        /// این فیلد نشان می دهد که آیا این آخرین فایل صورتحساب چرخه جاریست یا خیر
        /// Yes/No
        /// </summary>
        [XmlElement(ElementName = "LastPgInd", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public string LastPageIndicator { get; set; }
    }
}

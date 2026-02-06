using System.Xml.Serialization;

namespace Core.Paya.Shared.FtpFileModels.Pacs002.Receipt
{
    [XmlRoot(ElementName = "GrpHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class GroupHeader
    {
        /// <summary>
        /// شناسه فایل که بصورت بکتا توسط سامانه پایا مقدار دهی می شود
        /// </summary>
        [XmlElement(ElementName = "MsgId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string MessageIdentification { get; set; }

        /// <summary>
        /// تاریخ و زمان تولید فایل توسط سامانه پایا به فرمت شمسی
        /// YYYY-MM-DDThh:mm:ss
        /// </summary>
        [XmlElement(ElementName = "CreDtTm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string CreationDateTime { get; set; }
    }
}

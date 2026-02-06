using System.Xml.Serialization;

namespace Core.Paya.Shared.FtpFileModels.Pacs002.Reject
{
    [XmlRoot(ElementName = "OrgnlGrpInfAndSts", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class OriginalGroupInformationAndStatus
    {
        /// <summary>
        /// مقدار فیلد شناسه فایل اصلی 
        /// MsgId
        /// </summary>
        [XmlElement(ElementName = "OrgnlMsgId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string OriginalMessageIdentification { get; set; }

        /// <summary>
        /// نوع استاندارد فایل اصلی
        /// برابر با مقادیر زیر می باشد
        /// pacs.004.001.01 - pacs.008.001.01
        /// </summary>
        [XmlElement(ElementName = "OrgnlMsgNmId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string OriginalMessageNameIdentification { get; set; }

        /// <summary>
        /// مقدار ثابت برابر با:
        /// PART
        /// </summary>
        [XmlElement(ElementName = "GrpSts", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string GroupStatus { get; set; }
    }
}

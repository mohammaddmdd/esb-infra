using System.Xml.Serialization;

namespace Core.Paya.Shared.FtpFileModels.Pacs002.Reject
{
    [XmlRoot(ElementName = "Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class Document
    {
        [XmlElement(ElementName = "pacs.002.001.02", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public Pacs002Receipt Pacs002 { get; set; }
    }

    [XmlRoot(ElementName = "pacs.002.001.02", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class Pacs002Receipt
    {
        /// <summary>
        /// سرآیند دستور پرداخت برگشتی
        /// بازای تمام تراکنش ها یکبار تعریف می شود
        /// </summary>
        [XmlElement(ElementName = "GrpHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public GroupHeader GroupHeader { get; set; }

        /// <summary>
        /// بدنه رسید دریافت فایل
        /// بازای هر فایل یکبار تعریف می شود
        /// </summary>
        [XmlElement(ElementName = "OrgnlGrpInfAndSts", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public OriginalGroupInformationAndStatus OriginalGroupInformationAndStatus { get; set; }

        /// <summary>
        /// اطلاعات تراکنش های مردود شده
        /// </summary>
        [XmlElement(ElementName = "TxInfAndSts", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public List<TransactionInformationAndStatus> TransactionInformationAndStatuses { get; set; }
    }
}

using System.Xml.Serialization;

namespace Core.Paya.Shared.FtpFileModels.Pacs008
{
    /// <summary>
    /// سند دستور پرداخت
    /// CT-ICT
    /// </summary>
    [XmlRoot(ElementName = "Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class Document
    {
        [XmlElement(ElementName = "pacs.008.001.01", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public DocPacs008 Pacs008 { get; set; }
    }

    /// <summary>
    /// دستور پرداخت 
    /// CT-ICT
    /// </summary>
    [XmlRoot(ElementName = "CdtTrfTxInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
    public class DocPacs008
    {
        /// <summary>
        /// سرآیند دستور پرداخت
        /// بازای تمام تراکنش ها یکبار تعریف می شود
        /// </summary>
        [XmlElement(ElementName = "GrpHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public GroupHeader GroupHeader { get; set; }

        /// <summary>
        /// لیست تراکنش ها
        /// </summary>
        [XmlElement(ElementName = "CdtTrfTxInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01")]
        public List<CreditTransferTransactionInformation> CreditTransferTrxInformations { get; set; }
    }
}

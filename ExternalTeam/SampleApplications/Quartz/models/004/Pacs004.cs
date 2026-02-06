using System.Xml.Serialization;

namespace Quartz.models._004
{
    /// <summary>
    /// سند دستور پرداخت برگشتی
    /// RCT-IRCT
    /// </summary>
    [XmlRoot(ElementName = "Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class Document
    {
        [XmlElement(ElementName = "pacs.004.001.01", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public Pacs004 Pacs004 { get; set; }
    }
    /// <summary>
    /// دستور پرداخت برگشتی 
    /// CRT-IRCT
    /// </summary>
    [XmlRoot(ElementName = "pacs.004.001.01", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
    public class Pacs004
    {
        /// <summary>
        /// سرآیند دستور پرداخت برگشتی
        /// بازای تمام تراکنش ها یکبار تعریف می شود
        /// </summary>
        [XmlElement(ElementName = "GrpHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public GroupHeader GroupHeader { get; set; }

        /// <summary>
        /// لیست تراکنش ها
        /// </summary>
        [XmlElement(ElementName = "TxInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.004.001.01")]
        public List<TransactionInformation> TransactionInformations { get; set; }        
    }
}

using System.Xml.Serialization;

namespace Core.Paya.Shared.FtpFileModels.STMT
{
    /// <summary>
    /// صورتحساب هر چرخه
    /// </summary>
    [XmlRoot(ElementName = "Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class Document
    {
        [XmlElement(ElementName = "BkToCstmrStmtV01", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public BkToCstmrStmtV01 BkToCstmrStmtV01 { get; set; }
    }

    [XmlRoot(ElementName = "BkToCstmrStmtV01", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class BkToCstmrStmtV01
    {
        /// <summary>
        /// سرآیند دستور پرداخت
        /// بازای تمام تراکنش ها یکبار تعریف می شود
        /// </summary>        
        [XmlElement(ElementName = "GrpHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public GroupHeader GroupHeader { get; set; }

        [XmlElement(ElementName = "Stmt", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public Statement Statement { get; set; }
    }
}

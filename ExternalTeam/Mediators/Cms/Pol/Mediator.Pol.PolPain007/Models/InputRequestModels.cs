using System.Xml.Serialization;

namespace Mediator.Pol.PolPain007.Models
{
    [XmlRoot(ElementName = "Authstn", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
    public class Authstn
    {
        [XmlElement(ElementName = "Cd", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public string Cd { get; set; }
    }

    [XmlRoot(ElementName = "SchmeNm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
    public class SchmeNm
    {
        [XmlElement(ElementName = "Prtry", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public string Prtry { get; set; }
    }

    [XmlRoot(ElementName = "Othr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
    public class Othr
    {
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public string Id { get; set; }
        [XmlElement(ElementName = "SchmeNm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public SchmeNm SchmeNm { get; set; }
    }

    [XmlRoot(ElementName = "OrgId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
    public class OrgId
    {
        [XmlElement(ElementName = "Othr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public Othr Othr { get; set; }
    }

    [XmlRoot(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
    public class Id
    {
        [XmlElement(ElementName = "OrgId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public OrgId OrgId { get; set; }
    }

    [XmlRoot(ElementName = "InitgPty", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
    public class InitgPty
    {
        [XmlElement(ElementName = "Nm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public string Nm { get; set; }
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public Id Id { get; set; }
    }

    [XmlRoot(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
    public class FinInstnId
    {
        [XmlElement(ElementName = "BICFI", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public string BICFI { get; set; }
        [XmlElement(ElementName = "Othr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public Othr Othr { get; set; }
        [XmlElement(ElementName = "Nm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public string Nm { get; set; }
    }

    [XmlRoot(ElementName = "DbtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
    public class DbtrAgt
    {
        [XmlElement(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public FinInstnId FinInstnId { get; set; }

        [XmlElement(ElementName = "Othr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public Othr Othr { get; set; }
    }

    [XmlRoot(ElementName = "CdtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
    public class CdtrAgt
    {
        [XmlElement(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public FinInstnId FinInstnId { get; set; }
    }

    [XmlRoot(ElementName = "GrpHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
    public class GrpHdr
    {
        [XmlElement(ElementName = "MsgId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public string MsgId { get; set; }
        [XmlElement(ElementName = "CreDtTm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public string CreDtTm { get; set; }
        [XmlElement(ElementName = "Authstn", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public Authstn Authstn { get; set; }
        [XmlElement(ElementName = "NbOfTxs", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public string NbOfTxs { get; set; }
        [XmlElement(ElementName = "InitgPty", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public InitgPty InitgPty { get; set; }
        [XmlElement(ElementName = "DbtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public DbtrAgt DbtrAgt { get; set; }
        [XmlElement(ElementName = "CdtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public CdtrAgt CdtrAgt { get; set; }
    }

    [XmlRoot(ElementName = "OrgnlGrpInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
    public class OrgnlGrpInf
    {
        [XmlElement(ElementName = "OrgnlMsgId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public string OrgnlMsgId { get; set; }
        [XmlElement(ElementName = "OrgnlMsgNmId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public string OrgnlMsgNmId { get; set; }
        [XmlElement(ElementName = "OrgnlCreDtTm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public string OrgnlCreDtTm { get; set; }
    }

    [XmlRoot(ElementName = "RvslRsnInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
    public class RvslRsnInf
    {
        [XmlElement(ElementName = "AddtlInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public string AddtlInf { get; set; }
    }

    [XmlRoot(ElementName = "OrgnlInstdAmt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
    public class OrgnlInstdAmt
    {
        [XmlAttribute(AttributeName = "Ccy")]
        public string Ccy { get; set; }
        [XmlText]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "RvsdInstdAmt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
    public class RvsdInstdAmt
    {
        [XmlAttribute(AttributeName = "Ccy")]
        public string Ccy { get; set; }
        [XmlText]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "OrgnlTxRef", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
    public class OrgnlTxRef
    {
        [XmlElement(ElementName = "Purp", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public Purp Purp { get; set; }
    }

    [XmlRoot(ElementName = "Purp", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
    public class Purp
    {
        [XmlElement(ElementName = "Cd", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public string Cd { get; set; }
    }

    [XmlRoot(ElementName = "TxInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
    public class TxInf
    {
        [XmlElement(ElementName = "OrgnlEndToEndId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public string OrgnlEndToEndId { get; set; }
        [XmlElement(ElementName = "OrgnlInstdAmt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public OrgnlInstdAmt OrgnlInstdAmt { get; set; }
        [XmlElement(ElementName = "RvsdInstdAmt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public RvsdInstdAmt RvsdInstdAmt { get; set; }

        [XmlElement(ElementName = "OrgnlTxRef", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public OrgnlTxRef OrgnlTxRef { get; set; }
    }
    

    [XmlRoot(ElementName = "OrgnlPmtInfAndRvsl", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
    public class OrgnlPmtInfAndRvsl
    {
        [XmlElement(ElementName = "RvslPmtInfId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public string RvslPmtInfId { get; set; }
        [XmlElement(ElementName = "OrgnlPmtInfId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public string OrgnlPmtInfId { get; set; }
        [XmlElement(ElementName = "OrgnlNbOfTxs", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public string OrgnlNbOfTxs { get; set; }
        [XmlElement(ElementName = "OrgnlCtrlSum", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public string OrgnlCtrlSum { get; set; }
        [XmlElement(ElementName = "BtchBookg", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public string BtchBookg { get; set; }
        [XmlElement(ElementName = "PmtInfRvsl", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public string PmtInfRvsl { get; set; }
        [XmlElement(ElementName = "RvslRsnInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public RvslRsnInf RvslRsnInf { get; set; }
        [XmlElement(ElementName = "TxInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public TxInf TxInf { get; set; }
    }

    [XmlRoot(ElementName = "SplmtryData", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
    public class SplmtryData
    {
        [XmlElement(ElementName = "Envlp", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public Envlp Envlp { get; set; }  
    }

    [XmlRoot(ElementName = "Envlp", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
    public class Envlp
    {
        [XmlElement(ElementName = "Any", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public Any Any { get; set; }
    }

    [XmlRoot(ElementName = "Any", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
    public class Any
    {
        [XmlElement(ElementName = "SettlementType", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public string SettlementType { get; set; }
    }

    [XmlRoot(ElementName = "CstmrPmtRvsl", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
    public class CstmrPmtRvsl
    {
        [XmlElement(ElementName = "GrpHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public GrpHdr GrpHdr { get; set; }
        [XmlElement(ElementName = "OrgnlGrpInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public OrgnlGrpInf OrgnlGrpInf { get; set; }
        [XmlElement(ElementName = "OrgnlPmtInfAndRvsl", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public OrgnlPmtInfAndRvsl OrgnlPmtInfAndRvsl { get; set; }
        [XmlElement(ElementName = "SplmtryData", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public SplmtryData SplmtryData { get; set; }
    }

    [XmlRoot(ElementName = "Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
    public class InputRequest
    {
        [XmlElement(ElementName = "CstmrPmtRvsl", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.007.001.11")]
        public CstmrPmtRvsl CstmrPmtRvsl { get; set; }
        [XmlAttribute(AttributeName = "xmlns")]
        public string Xmlns { get; set; }
    }
}

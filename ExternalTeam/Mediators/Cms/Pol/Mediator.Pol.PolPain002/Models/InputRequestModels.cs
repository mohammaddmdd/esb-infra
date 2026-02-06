using System.Xml.Serialization;

namespace Mediator.Pol.PolPain002.Models
{
    [XmlRoot(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
    public class FinInstnId
    {
        [XmlElement(ElementName = "BICFI", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
        public string BICFI { get; set; }
    }

    [XmlRoot(ElementName = "DbtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
    public class DbtrAgt
    {
        [XmlElement(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
        public FinInstnId FinInstnId { get; set; }
    }

    [XmlRoot(ElementName = "GrpHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
    public class GrpHdr
    {
        [XmlElement(ElementName = "MsgId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
        public string MsgId { get; set; }
        [XmlElement(ElementName = "CreDtTm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
        public string CreDtTm { get; set; }
        [XmlElement(ElementName = "DbtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
        public DbtrAgt DbtrAgt { get; set; }
    }

    [XmlRoot(ElementName = "OrgnlGrpInfAndSts", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
    public class OrgnlGrpInfAndSts
    {
        [XmlElement(ElementName = "OrgnlMsgId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
        public string OrgnlMsgId { get; set; }
        [XmlElement(ElementName = "OrgnlMsgNmId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
        public string OrgnlMsgNmId { get; set; }
        [XmlElement(ElementName = "OrgnlCreDtTm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
        public string OrgnlCreDtTm { get; set; }
        [XmlElement(ElementName = "GrpSts", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
        public string GrpSts { get; set; }
        [XmlElement(ElementName = "StsRsnInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
        public StsRsnInf StsRsnInf { get; set; }
    }

    [XmlRoot(ElementName = "Orgtr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
    public class Orgtr
    {
        [XmlElement(ElementName = "Nm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
        public string Nm { get; set; }
    }

    [XmlRoot(ElementName = "Rsn", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
    public class Rsn
    {
        [XmlElement(ElementName = "Cd", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
        public string Cd { get; set; }
    }

    [XmlRoot(ElementName = "StsRsnInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
    public class StsRsnInf
    {
        [XmlElement(ElementName = "Orgtr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
        public Orgtr Orgtr { get; set; }

        [XmlElement(ElementName = "Rsn", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
        public Rsn Rsn { get; set; }

        [XmlElement(ElementName = "AddtlInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
        public string AddtlInf { get; set; }
    }

    [XmlRoot(ElementName = "TxInfAndSts", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
    public class TxInfAndSts
    {
        [XmlElement(ElementName = "AccptncDtTm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
        public string AccptncDtTm { get; set; }
    }

    [XmlRoot(ElementName = "OrgnlPmtInfAndSts", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
    public class OrgnlPmtInfAndSts
    {
        [XmlElement(ElementName = "OrgnlPmtInfId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
        public string OrgnlPmtInfId { get; set; }
        [XmlElement(ElementName = "OrgnlCtrlSum", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
        public string OrgnlCtrlSum { get; set; }
        [XmlElement(ElementName = "StsRsnInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
        public StsRsnInf StsRsnInf { get; set; }
        [XmlElement(ElementName = "TxInfAndSts", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
        public TxInfAndSts TxInfAndSts { get; set; }
    }

    [XmlRoot(ElementName = "CstmrPmtStsRpt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
    public class CstmrPmtStsRpt
    {
        [XmlElement(ElementName = "GrpHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
        public GrpHdr GrpHdr { get; set; }
        [XmlElement(ElementName = "OrgnlGrpInfAndSts", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
        public OrgnlGrpInfAndSts OrgnlGrpInfAndSts { get; set; }
        [XmlElement(ElementName = "OrgnlPmtInfAndSts", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
        public OrgnlPmtInfAndSts OrgnlPmtInfAndSts { get; set; }
    }

    [XmlRoot(ElementName = "Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
    public class InputRequest
    {
        [XmlElement(ElementName = "CstmrPmtStsRpt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.002.001.12")]
        public CstmrPmtStsRpt CstmrPmtStsRpt { get; set; }
        [XmlAttribute(AttributeName = "xmlns")]
        public string Xmlns { get; set; }
    }
}

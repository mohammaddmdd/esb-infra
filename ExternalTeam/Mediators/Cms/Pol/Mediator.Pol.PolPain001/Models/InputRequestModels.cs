

using System.Xml.Serialization;

namespace Mediator.Pol.PolPain001.Models
{
    [XmlRoot(ElementName = "Authstn", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class Authstn
    {
        [XmlElement(ElementName = "Cd", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string Cd { get; set; }
    }

    [XmlRoot(ElementName = "InitgPty", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class InitgPty
    {
        [XmlElement(ElementName = "Nm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string Nm { get; set; }
    }

    [XmlRoot(ElementName = "InitnSrc", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class InitnSrc
    {
        [XmlElement(ElementName = "Nm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string Nm { get; set; }
    }

    [XmlRoot(ElementName = "GrpHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class GrpHdr
    {
        [XmlElement(ElementName = "MsgId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string MsgId { get; set; }
        [XmlElement(ElementName = "CreDtTm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string CreDtTm { get; set; }
        [XmlElement(ElementName = "Authstn", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public Authstn Authstn { get; set; }
        [XmlElement(ElementName = "NbOfTxs", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string NbOfTxs { get; set; }
        [XmlElement(ElementName = "InitgPty", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public InitgPty InitgPty { get; set; }
        [XmlElement(ElementName = "InitnSrc", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public InitnSrc InitnSrc { get; set; }
    }

    [XmlRoot(ElementName = "ReqdExctnDt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class ReqdExctnDt
    {
        [XmlElement(ElementName = "Dt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string Dt { get; set; }
    }

    [XmlRoot(ElementName = "PstlAdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class PstlAdr
    {
        [XmlElement(ElementName = "PstCd", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string PstCd { get; set; }
        [XmlElement(ElementName = "AdrLine", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string AdrLine { get; set; }
    }

    [XmlRoot(ElementName = "Othr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class Othr
    {
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string Id { get; set; }
    }

    [XmlRoot(ElementName = "PrvtId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class PrvtId
    {
        [XmlElement(ElementName = "Othr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public Othr Othr { get; set; }
    }

    [XmlRoot(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class Id
    {
        [XmlElement(ElementName = "PrvtId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public PrvtId PrvtId { get; set; }
        [XmlElement(ElementName = "IBAN", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string IBAN { get; set; }
    }

    [XmlRoot(ElementName = "Dbtr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class Dbtr
    {
        [XmlElement(ElementName = "Nm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string Nm { get; set; }
        [XmlElement(ElementName = "PstlAdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public PstlAdr PstlAdr { get; set; }
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public Id Id { get; set; }
    }

    [XmlRoot(ElementName = "DbtrAcct", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class DbtrAcct
    {
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public Id Id { get; set; }
    }

    [XmlRoot(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class FinInstnId
    {
        [XmlElement(ElementName = "BICFI", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string BICFI { get; set; }
    }

    [XmlRoot(ElementName = "DbtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class DbtrAgt
    {
        [XmlElement(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public FinInstnId FinInstnId { get; set; }
    }

    [XmlRoot(ElementName = "PmtId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class PmtId
    {
        [XmlElement(ElementName = "EndToEndId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string EndToEndId { get; set; }

        [XmlElement(ElementName = "InstrId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string InstrId { get; set; }
    }

    [XmlRoot(ElementName = "InstdAmt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class InstdAmt
    {
        [XmlAttribute(AttributeName = "Ccy")]
        public string Ccy { get; set; }
        [XmlText]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "Amt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class Amt
    {
        [XmlElement(ElementName = "InstdAmt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public InstdAmt InstdAmt { get; set; }
    }

    [XmlRoot(ElementName = "CdtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class CdtrAgt
    {
        [XmlElement(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public FinInstnId FinInstnId { get; set; }
    }

    [XmlRoot(ElementName = "Cdtr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class Cdtr
    {
        [XmlElement(ElementName = "Nm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string Nm { get; set; }
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public Id Id { get; set; }
    }

    [XmlRoot(ElementName = "CdtrAcct", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class CdtrAcct
    {
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public Id Id { get; set; }
    }

    [XmlRoot(ElementName = "Purp", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class Purp
    {
        [XmlElement(ElementName = "Cd", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string Cd { get; set; }
    }

    [XmlRoot(ElementName = "RmtInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class RmtInf
    {
        [XmlElement(ElementName = "Ustrd", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string Ustrd { get; set; }
    }

    [XmlRoot(ElementName = "Authorization", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class Authorization
    {
        [XmlElement(ElementName = "TrackId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string TrackId { get; set; }
        [XmlElement(ElementName = "Method", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string Method { get; set; }
        [XmlElement(ElementName = "Value", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string Value { get; set; }
    }

    [XmlRoot(ElementName = "MandateInfo", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class MandateInfo
    {
        [XmlElement(ElementName = "MndtId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string MndtId { get; set; }
        [XmlElement(ElementName = "MndtReqNb", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string MndtReqNb { get; set; }
    }

    [XmlRoot(ElementName = "Any", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class Any
    {
        [XmlElement(ElementName = "Authorization", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public Authorization Authorization { get; set; }
        [XmlElement(ElementName = "SettlementType", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string SettlementType { get; set; }
        [XmlElement(ElementName = "MandateInfo", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public MandateInfo MandateInfo { get; set; }
    }

    [XmlRoot(ElementName = "Envlp", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class Envlp
    {
        [XmlElement(ElementName = "Any", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public Any Any { get; set; }
    }

    [XmlRoot(ElementName = "SplmtryData", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class SplmtryData
    {
        [XmlElement(ElementName = "Envlp", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public Envlp Envlp { get; set; }
    }

    [XmlRoot(ElementName = "CdtTrfTxInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class CdtTrfTxInf
    {
        [XmlElement(ElementName = "PmtId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public PmtId PmtId { get; set; }
        [XmlElement(ElementName = "Amt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public Amt Amt { get; set; }
        [XmlElement(ElementName = "CdtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public CdtrAgt CdtrAgt { get; set; }
        [XmlElement(ElementName = "Cdtr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public Cdtr Cdtr { get; set; }
        [XmlElement(ElementName = "CdtrAcct", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public CdtrAcct CdtrAcct { get; set; }
        [XmlElement(ElementName = "Purp", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public Purp Purp { get; set; }
        [XmlElement(ElementName = "RmtInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public RmtInf RmtInf { get; set; }

        [XmlElement(ElementName = "SplmtryData", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public SplmtryData SplmtryData { get; set; }
    }

    [XmlRoot(ElementName = "PmtInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class PmtInf
    {
        [XmlElement(ElementName = "PmtInfId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string PmtInfId { get; set; }
        [XmlElement(ElementName = "PmtMtd", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public string PmtMtd { get; set; }
        [XmlElement(ElementName = "ReqdExctnDt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public ReqdExctnDt ReqdExctnDt { get; set; }
        [XmlElement(ElementName = "Dbtr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public Dbtr Dbtr { get; set; }
        [XmlElement(ElementName = "DbtrAcct", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public DbtrAcct DbtrAcct { get; set; }
        [XmlElement(ElementName = "DbtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public DbtrAgt DbtrAgt { get; set; }
        [XmlElement(ElementName = "CdtTrfTxInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public CdtTrfTxInf CdtTrfTxInf { get; set; }
    }

    [XmlRoot(ElementName = "CstmrCdtTrfInitn", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class CstmrCdtTrfInitn
    {
        [XmlElement(ElementName = "GrpHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public GrpHdr GrpHdr { get; set; }
        [XmlElement(ElementName = "PmtInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public PmtInf PmtInf { get; set; }
    }

    [XmlRoot(ElementName = "Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
    public class InputRequest
    {
        [XmlElement(ElementName = "CstmrCdtTrfInitn", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.001.001.11")]
        public CstmrCdtTrfInitn CstmrCdtTrfInitn { get; set; }
        [XmlAttribute(AttributeName = "xmlns")]
        public string Xmlns { get; set; }
    }

}

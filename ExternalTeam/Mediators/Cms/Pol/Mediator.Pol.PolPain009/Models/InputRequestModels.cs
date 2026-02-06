using System.Xml.Serialization;

namespace Mediator.Pol.PolPain009.Models
{
    [XmlRoot(ElementName = "Authstn", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class Authstn
    {
        [XmlElement(ElementName = "Cd", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public string Cd { get; set; }
    }

    [XmlRoot(ElementName = "GrpHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class GrpHdr
    {
        [XmlElement(ElementName = "MsgId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public string MsgId { get; set; }
        [XmlElement(ElementName = "CreDtTm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public string CreDtTm { get; set; }
        [XmlElement(ElementName = "Authstn", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public Authstn Authstn { get; set; }
    }

    [XmlRoot(ElementName = "SvcLvl", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class SvcLvl
    {
        [XmlElement(ElementName = "Prtry", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public string Prtry { get; set; }
    }

    [XmlRoot(ElementName = "Tp", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class Tp
    {
        [XmlElement(ElementName = "SvcLvl", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public SvcLvl SvcLvl { get; set; }
        [XmlElement(ElementName = "CdOrPrtry", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public CdOrPrtry CdOrPrtry { get; set; }
    }

    [XmlRoot(ElementName = "Prd", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class Prd
    {
        [XmlElement(ElementName = "Tp", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public string Tp { get; set; }
        [XmlElement(ElementName = "CntPerPrd", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public string CntPerPrd { get; set; }
    }

    [XmlRoot(ElementName = "Frqcy", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class Frqcy
    {
        [XmlElement(ElementName = "Prd", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public Prd Prd { get; set; }
    }

    [XmlRoot(ElementName = "Drtn", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class Drtn
    {
        [XmlElement(ElementName = "FrDt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public string FrDt { get; set; }
        [XmlElement(ElementName = "ToDt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public string ToDt { get; set; }
    }

    [XmlRoot(ElementName = "Ocrncs", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class Ocrncs
    {
        [XmlElement(ElementName = "SeqTp", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public string SeqTp { get; set; }
        [XmlElement(ElementName = "Frqcy", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public Frqcy Frqcy { get; set; }
        [XmlElement(ElementName = "Drtn", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public Drtn Drtn { get; set; }
    }

    [XmlRoot(ElementName = "MaxAmt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class MaxAmt
    {
        [XmlAttribute(AttributeName = "Ccy")]
        public string Ccy { get; set; }
        [XmlText]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "Othr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class Othr
    {
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public string Id { get; set; }
    }

    [XmlRoot(ElementName = "OrgId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class OrgId
    {
        [XmlElement(ElementName = "Othr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public Othr Othr { get; set; }
    }

    [XmlRoot(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class Id
    {
        [XmlElement(ElementName = "OrgId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public OrgId OrgId { get; set; }
        [XmlElement(ElementName = "IBAN", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public string IBAN { get; set; }
        [XmlElement(ElementName = "PrvtId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public PrvtId PrvtId { get; set; }
    }

    [XmlRoot(ElementName = "Cdtr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class Cdtr
    {
        [XmlElement(ElementName = "Nm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public string Nm { get; set; }
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public Id Id { get; set; }
    }

    [XmlRoot(ElementName = "CdtrAcct", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class CdtrAcct
    {
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public Id Id { get; set; }
    }

    [XmlRoot(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class FinInstnId
    {
        [XmlElement(ElementName = "BICFI", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public string BICFI { get; set; }
    }

    [XmlRoot(ElementName = "CdtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class CdtrAgt
    {
        [XmlElement(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public FinInstnId FinInstnId { get; set; }
    }

    [XmlRoot(ElementName = "PrvtId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class PrvtId
    {
        [XmlElement(ElementName = "Othr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public Othr Othr { get; set; }
    }

    [XmlRoot(ElementName = "CtctDtls", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class CtctDtls
    {
        [XmlElement(ElementName = "MobNb", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public string MobNb { get; set; }
    }

    [XmlRoot(ElementName = "Dbtr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class Dbtr
    {
        [XmlElement(ElementName = "Nm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public string Nm { get; set; }
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public Id Id { get; set; }
        [XmlElement(ElementName = "CtctDtls", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public CtctDtls CtctDtls { get; set; }
    }

    [XmlRoot(ElementName = "DbtrAcct", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class DbtrAcct
    {
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public Id Id { get; set; }
    }

    [XmlRoot(ElementName = "DbtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class DbtrAgt
    {
        [XmlElement(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public FinInstnId FinInstnId { get; set; }
    }

    [XmlRoot(ElementName = "CdOrPrtry", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class CdOrPrtry
    {
        [XmlElement(ElementName = "Cd", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public string Cd { get; set; }
    }

    [XmlRoot(ElementName = "RfrdDoc", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class RfrdDoc
    {
        [XmlElement(ElementName = "Tp", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public Tp Tp { get; set; }
    }

    [XmlRoot(ElementName = "Authorization", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class Authorization
    {
        [XmlElement(ElementName = "TrackId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public string TrackId { get; set; }
        [XmlElement(ElementName = "Method", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public string Method { get; set; }
        [XmlElement(ElementName = "Value", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public string Value { get; set; }
    }

    [XmlRoot(ElementName = "Any", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class Any
    {
        [XmlElement(ElementName = "Authorization", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public Authorization Authorization { get; set; }
    }

    [XmlRoot(ElementName = "Envlp", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class Envlp
    {
        [XmlElement(ElementName = "Any", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public Any Any { get; set; }
    }

    [XmlRoot(ElementName = "SplmtryData", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class SplmtryData
    {
        [XmlElement(ElementName = "Envlp", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public Envlp Envlp { get; set; }
    }

    [XmlRoot(ElementName = "Mndt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class Mndt
    {
        [XmlElement(ElementName = "MndtReqId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public string MndtReqId { get; set; }
        [XmlElement(ElementName = "Cnclble", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public string Cnclble { get; set; }
        [XmlElement(ElementName = "SusPndble", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public string SusPndble { get; set; }
        [XmlElement(ElementName = "Tp", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public Tp Tp { get; set; }
        [XmlElement(ElementName = "Ocrncs", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public Ocrncs Ocrncs { get; set; }
        [XmlElement(ElementName = "TrckgInd", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public string TrckgInd { get; set; }
        [XmlElement(ElementName = "MaxAmt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public MaxAmt MaxAmt { get; set; }
        [XmlElement(ElementName = "Cdtr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public Cdtr Cdtr { get; set; }
        [XmlElement(ElementName = "CdtrAcct", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public CdtrAcct CdtrAcct { get; set; }
        [XmlElement(ElementName = "CdtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public CdtrAgt CdtrAgt { get; set; }
        [XmlElement(ElementName = "Dbtr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public Dbtr Dbtr { get; set; }
        [XmlElement(ElementName = "DbtrAcct", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public DbtrAcct DbtrAcct { get; set; }
        [XmlElement(ElementName = "DbtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public DbtrAgt DbtrAgt { get; set; }
        [XmlElement(ElementName = "RfrdDoc", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public RfrdDoc RfrdDoc { get; set; }
        [XmlElement(ElementName = "SplmtryData", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public SplmtryData SplmtryData { get; set; }
    }

    [XmlRoot(ElementName = "MndtInitnReq", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class MndtInitnReq
    {
        [XmlElement(ElementName = "GrpHdr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public GrpHdr GrpHdr { get; set; }
        [XmlElement(ElementName = "Mndt", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public Mndt Mndt { get; set; }
    }

    [XmlRoot(ElementName = "Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
    public class InputRequest
    {
        [XmlElement(ElementName = "MndtInitnReq", Namespace = "urn:iso:std:iso:20022:tech:xsd:pain.009.001.08")]
        public MndtInitnReq MndtInitnReq { get; set; }
        [XmlAttribute(AttributeName = "xmlns")]
        public string Xmlns { get; set; }
    }
}

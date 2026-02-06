using System.Xml.Serialization;

namespace Mediator.Pol.PolAcmt024.Models;

[XmlRoot(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
public class FinInstnId
{
    [XmlElement(ElementName = "BICFI", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public string BICFI { get; set; }
    [XmlElement(ElementName = "Nm", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public string Nm { get; set; }
}

[XmlRoot(ElementName = "Agt", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
public class Agt
{
    [XmlElement(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public FinInstnId FinInstnId { get; set; }
}

[XmlRoot(ElementName = "Assgnr", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
public class Assgnr
{
    [XmlElement(ElementName = "Agt", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public Agt Agt { get; set; }
}

[XmlRoot(ElementName = "Assgne", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
public class Assgne
{
    [XmlElement(ElementName = "Agt", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public Agt Agt { get; set; }
}

[XmlRoot(ElementName = "Assgnmt", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
public class Assgnmt
{
    [XmlElement(ElementName = "MsgId", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public string MsgId { get; set; }
    [XmlElement(ElementName = "CreDtTm", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public string CreDtTm { get; set; }
    [XmlElement(ElementName = "Assgnr", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public Assgnr Assgnr { get; set; }
    [XmlElement(ElementName = "Assgne", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public Assgne Assgne { get; set; }
}

[XmlRoot(ElementName = "OrgnlAssgnmt", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
public class OrgnlAssgnmt
{
    [XmlElement(ElementName = "MsgId", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public string MsgId { get; set; }
    [XmlElement(ElementName = "CreDtTm", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public string CreDtTm { get; set; }
}

[XmlRoot(ElementName = "Rsn", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
public class Rsn
{
    [XmlElement(ElementName = "Prtry", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public string Prtry { get; set; }
}

[XmlRoot(ElementName = "Rpt", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
public class Rpt
{
    [XmlElement(ElementName = "OrgnlId", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public string OrgnlId { get; set; }
    [XmlElement(ElementName = "Vrfctn", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public string Vrfctn { get; set; }
    [XmlElement(ElementName = "Rsn", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public Rsn Rsn { get; set; }
}

[XmlRoot(ElementName = "AuthData", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
public class AuthData
{
    [XmlElement(ElementName = "CmpltRegCustLnk", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public string CmpltRegCustLnk { get; set; }
    [XmlElement(ElementName = "actCd", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public string ActCd { get; set; }
}

[XmlRoot(ElementName = "Errors", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
public class Errors
{
    [XmlElement(ElementName = "Error", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public Error Error { get; set; }
   
}

[XmlRoot(ElementName = "Error", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
public class Error
{
    [XmlElement(ElementName = "Code", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public string Code { get; set; }

    [XmlElement(ElementName = "Name", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public string Name { get; set; }

    [XmlElement(ElementName = "Description", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public string Description { get; set; }

}

[XmlRoot(ElementName = "Envlp", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
public class Envlp
{
    [XmlElement(ElementName = "AuthData", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public AuthData AuthData { get; set; }

    [XmlElement(ElementName = "Errors", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public Errors Errors { get; set; }

    [XmlElement(ElementName = "CustomerStatus", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public string CustomerStatus { get; set; }

    [XmlElement(ElementName = "IbanStatus", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public string IbanStatus { get; set; }
}

[XmlRoot(ElementName = "SplmtryData", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
public class SplmtryData
{
    [XmlElement(ElementName = "Envlp", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public Envlp Envlp { get; set; }
}

[XmlRoot(ElementName = "IdVrfctnRpt", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
public class IdVrfctnRpt
{
    [XmlElement(ElementName = "Assgnmt", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public Assgnmt Assgnmt { get; set; }
    [XmlElement(ElementName = "OrgnlAssgnmt", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public OrgnlAssgnmt OrgnlAssgnmt { get; set; }
    [XmlElement(ElementName = "Rpt", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public Rpt Rpt { get; set; }
    [XmlElement(ElementName = "SplmtryData", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public SplmtryData SplmtryData { get; set; }
}

[XmlRoot(ElementName = "Document", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
public class InputRequest
{
    [XmlElement(ElementName = "IdVrfctnRpt", Namespace = "urn:iso:std:iso:20022:tech:xsd:acmt.024.001.03")]
    public IdVrfctnRpt IdVrfctnRpt { get; set; }
}

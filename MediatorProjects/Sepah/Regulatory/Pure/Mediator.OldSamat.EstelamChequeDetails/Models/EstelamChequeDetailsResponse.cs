using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.OldSamat.EstelamChequeDetails.Models
{
    [XmlRoot(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class Error
    {
        [XmlElement(ElementName = "ErrorCd", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string ErrorCd { get; set; }
        [XmlElement(ElementName = "ErrorDsc", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string ErrorDsc { get; set; }
    }

    [XmlRoot(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class Errors
    {
        [XmlElement(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public List<Error> Error { get; set; }
    }

    public class AmSukht
    {
        public string Nil { get; set; }
    }

    [XmlRoot(ElementName = "EstelamChequeDetailsResult", Namespace = "http://portal.pbn.net")]
    public class EstelamChequeDetailsResult
    {
        [XmlElement(ElementName = "ReturnValue")]
        public ReturnValue ReturnValue { get; set; } = null;

        [XmlElement(ElementName = "HasError")]
        public bool? HasError { get; set; }
        
        [XmlElement(ElementName = "ErrorCode")]
        public string ErrorCode { get; set; }

        [XmlElement(ElementName = "ErrorMsg")]
        public string ErrorMsg { get; set; }

    }

    [XmlRoot(ElementName = "ReturnValue")]
    public class ReturnValue
    {
        public string IDNO { get; set; }
        public string Name { get; set; }
        public string NOSbt { get; set; }
        public string DTSbt { get; set; }
        public string CDSbt { get; set; }
        public List<ChequeDTO> ChequeItem { get; set; }
    }

    [XmlRoot(ElementName = "ChequeItem")]
    public class ChequeItem
    {
        public List<ChequeDTO> ChequeDTO { get; set; }
    }

    [XmlRoot(ElementName = "ChequeDTO")]
    public class ChequeDTO
    {
        public string IDCHQ { get; set; }
        public string CDBNK { get; set; }
        public string CDSHB { get; set; }
        public string DESC { get; set; }
        public string ACCNTNO { get; set; }
        public string NOCHQ { get; set; }
        public string AMCHQ { get; set; }
        public string DTCHQ { get; set; }
        public string BCKDTCHQ { get; set; }
        public string CDARZ { get; set; }
        public string CONVRATE { get; set; }
    }

    [XmlRoot(ElementName = "EstelamChequeDetailsResponse", Namespace = "http://portal.pbn.net")]
    public class EstelamChequeDetailsResponse
    {
        [XmlElement(ElementName = "EstelamChequeDetailsResult")]
        public EstelamChequeDetailsResult EstelamChequeDetailsResult { get; set; }
    }

    [XmlRoot(ElementName = "Body")]
    public class Body
    {
        [XmlElement(ElementName = "EstelamChequeDetailsResponse", Namespace = "http://portal.pbn.net")]
        public EstelamChequeDetailsResponse EstelamChequeDetailsResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Envelope
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
    }
}

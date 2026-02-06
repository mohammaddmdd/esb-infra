using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.OldSamat.EstelamCheque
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



    [XmlRoot(ElementName = "EstelamChequeResult", Namespace = "http://portal.pbn.net")]
    public class EstelamChequeResult
    {
        [XmlElement(ElementName = "ReturnValue")]
        public string ReturnValue { get; set; }

        [XmlElement(ElementName = "HasError")]
        public Boolean HasError { get; set; }
        //It Is Essential

        [XmlElement(ElementName = "ErrorCode")]
        public string ErrorCode { get; set; }

        [XmlElement(ElementName = "ErrorMsg")]
        public string ErrorMsg { get; set; }



    }

    [XmlRoot(ElementName = "EstelamChequeResponse", Namespace = "http://portal.pbn.net")]
    public class EstelamChequeResponse
    {
        [XmlElement(ElementName = "EstelamChequeResult")]
        public EstelamChequeResult EstelamChequeResult { get; set; }
    }

    [XmlRoot(ElementName = "Body")]
    public class Body
    {
        [XmlElement(ElementName = "EstelamChequeResponse", Namespace = "http://portal.pbn.net")]
        public EstelamChequeResponse EstelamChequeResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Envelope
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
    }



}

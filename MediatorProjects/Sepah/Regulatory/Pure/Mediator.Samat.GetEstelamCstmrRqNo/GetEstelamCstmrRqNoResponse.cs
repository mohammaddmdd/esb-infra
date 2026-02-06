using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Samat.GetEstelamCstmrRqNo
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

    public class EstelamCstmrRqNoRow
    {
        public string BankCode { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
        public string RequestNum { get; set; }
        public string ShobeCode { get; set; }
    }

    public class EstelamRows
    {
        //Essential
        [XmlElement(ElementName = "EstelamCstmrRqNoRow", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public List<EstelamCstmrRqNoRow> EstelamCstmrRqNoRow { get; set; }
    }

    public class ReturnValue
    {
        public string CustomerType { get; set; }
        public string DateEstlm { get; set; }
        public EstelamRows EstelamRows { get; set; }
        public string LegalId { get; set; }
        public string NationalCd { get; set; }
        public string ShenaseEstlm { get; set; }
        public string ShenaseRes { get; set; }
    }

    public class GetEstelamCstmrRqNoResult
    {
        //Essential
        [XmlElement(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public Errors Errors { get; set; }
        //Essential
        [XmlElement(ElementName = "HasError", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string HasError { get; set; }
        //Essential
        [XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public ReturnValue ReturnValue { get; set; }
    }

    public class GetEstelamCstmrRqNoResponse
    {
        public GetEstelamCstmrRqNoResult GetEstelamCstmrRqNoResult { get; set; }
    }

    public class Body
    {
        //Essential
        [XmlElement(ElementName = "GetEstelamCstmrRqNoResponse", Namespace = "http://tempuri.org/")]
        public GetEstelamCstmrRqNoResponse GetEstelamCstmrRqNoResponse { get; set; }
    }

    //Essential
    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Envelope
    {
        public Body Body { get; set; }
    }

}

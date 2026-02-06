using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Samat.GetEstelamAsli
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

    //[XmlRoot(ElementName = "EstelamAsliRow", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class EstelamAsliRow
    {
        public string AdamSabtSanadEntezami { get; set; }
        public string AmBedehiKol { get; set; }
        public string AmBenefit { get; set; }
        public string AmDirkard { get; set; }
        public string AmEltezam { get; set; }
        public string AmMashkuk { get; set; }
        public string AmMoavagh { get; set; }
        public string AmOriginal { get; set; }
        public string AmSarResid { get; set; }
        public AmSukht AmSukht { get; set; }
        public string AmTahod { get; set; }
        public string ArzCode { get; set; }
        public string BankCode { get; set; }
        public string DasteBandi { get; set; }
        public string Date { get; set; }
        public string DateEstehal { get; set; }
        public string DateSarResid { get; set; }
        public string Estehal { get; set; }
        public string HadafAzDaryaft { get; set; }
        public string MainIdNo { get; set; }
        public string MainLName { get; set; }
        public string MainLgId { get; set; }
        public string MainName { get; set; }
        public string PlaceCdMasraf { get; set; }
        public string RequestNum { get; set; }
        public string RequstType { get; set; }
        public string RsrcTamin { get; set; }
        public string ShobeCode { get; set; }
        public string ShobeName { get; set; }
        public string Type { get; set; }
    }

    [XmlRoot(ElementName = "EstelamAsliRows", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class EstelamAsliRows
    {
        public EstelamAsliRow EstelamAsliRow { get; set; }
    }

    [XmlRoot(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class ReturnValue
    {
        public string BadHesabiDate { get; set; }
        public string Country { get; set; }
        public string CustomerType { get; set; }
        public string DateEstlm { get; set; }
        public EstelamAsliRows EstelamAsliRows { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
        public string LegalId { get; set; }
        public string NationalCd { get; set; }
        public string ShenaseEstlm { get; set; }
        public string ShenaseRes { get; set; }
    }

    [XmlRoot(ElementName = "GetEstelamAsliResult", Namespace = "http://tempuri.org/")]
    public class GetEstelamAsliResult
    {
        [XmlElement(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public Errors Errors { get; set; }
        [XmlElement(ElementName = "HasError", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string HasError { get; set; }
        //It Is Essential
        [XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public ReturnValue ReturnValue { get; set; }
    }

    [XmlRoot(ElementName = "GetEstelamAsliResponse", Namespace = "http://tempuri.org/")]
    public class GetEstelamAsliResponse
    {
        [XmlElement(ElementName = "GetEstelamAsliResult", Namespace = "http://tempuri.org/")]
        public GetEstelamAsliResult GetEstelamAsliResult { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "GetEstelamAsliResponse", Namespace = "http://tempuri.org/")]
        public GetEstelamAsliResponse GetEstelamAsliResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Envelope
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
    }
}

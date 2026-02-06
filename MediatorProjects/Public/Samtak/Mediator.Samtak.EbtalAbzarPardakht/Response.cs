using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Samtak.EbtalAbzarPardakht
{
    [XmlRoot(ElementName = "errorList")]
    public class ErrorList
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "dsc")]
        public string Dsc { get; set; }
    }

    [XmlRoot(ElementName = "return", Namespace = "")]
    public class Return
    {
        [XmlElement(ElementName = "errorList")]
        public List<ErrorList> ErrorList { get; set; }
    }

    [XmlRoot(ElementName = "ebtalAbzarPardakhtResponse", Namespace = "http://webservice/")]
    public class EbtalAbzarPardakhtResponse
    {
        [XmlElement(ElementName = "return", Namespace = "")]
        public Return Return { get; set; }
        [XmlAttribute(AttributeName = "ns2", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Ns2 { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "ebtalAbzarPardakhtResponse", Namespace = "http://webservice/")]
        public EbtalAbzarPardakhtResponse EbtalAbzarPardakhtResponse { get; set; }
        [XmlElement(ElementName = "Fault", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Fault Fault { get; set; }

    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Envelope
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
        [XmlAttribute(AttributeName = "soap", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Soap { get; set; }
    }

    [XmlRoot(ElementName = "Fault", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Fault
    {
        [XmlElement(ElementName = "faultcode", Namespace = "")]
        public string FaultCode { get; set; }
        [XmlElement(ElementName = "faultstring", Namespace = "")]
        public string FaultString { get; set; }
    }


    public class SabtSefareshDTO
    {
        public string ShomarehSabtSefaresh { get; set; }
        public string SabtSefareshType { get; set; }
        public string BankShobehCode { get; set; }
        public string NameMotaghazi { get; set; }
        public string CodeMelliMotaghazi { get; set; }
        public string ShenasehMelliMotaghazi { get; set; }
        public string ShomarehKartBazarganiMotaghazi { get; set; }
        public string ShomarehMobileMotaghazi { get; set; }
        public string FaaliatMotaghazi { get; set; }
        public string MalekiatMotaghazi { get; set; }
        public string CodeEghtesadiMotaghazi { get; set; }
        public string ShomarehProforma { get; set; }
        public string TarikhProforma { get; set; }
        public string TarikhEnghezaProforma { get; set; }
        public string NameForoushandeh { get; set; }
        public string ShenasehForoushandeh { get; set; }
        public string KeshvarZinaf { get; set; }
        public string GharardadType { get; set; }
        public string HamlBeDafeat { get; set; }
        public string TarigheHaml { get; set; }
        public string GomrokeMaghsad { get; set; }
        public string ArzCode { get; set; }
        public List<KalaSamtakDTO> kalaList { get; set; }

    }

    public class KalaSamtakDTO
    {
        public string ShomarehTarefeh { get; set; }
        public string TedadOrMeghdar { get; set; }
        public string VahedCode { get; set; }
        public string MablaghFOB { get; set; }
    }

    public class OperationResult
    {
        public List<ErrorWarningDTO> ErrorList;
        public List<ErrorWarningDTO> WarningList;
    }

    public class ErrorWarningDTO
    {
        public string Code { get; set; }
        public string Dsc { get; set; }
        public string ValidatedValue { get; set; }

    }

}

using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Samtak.GetSabtSefareshByShomarehAbzarPardakht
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
        [XmlElement(ElementName = "arzCode")]
        public string ArzCode { get; set; }
        [XmlElement(ElementName = "bankShobehCode")]
        public string BankShobehCode { get; set; }
        [XmlElement(ElementName = "codeEghtesadiMotaghazi")]
        public string CodeEghtesadiMotaghazi { get; set; }
        [XmlElement(ElementName = "codeMelliMotaghazi")]
        public string CodeMelliMotaghazi { get; set; }
        [XmlElement(ElementName = "faaliatMotaghazi")]
        public string FaaliatMotaghazi { get; set; }
        [XmlElement(ElementName = "gharardadType")]
        public string GharardadType { get; set; }
        [XmlElement(ElementName = "gomrokeMaghsad")]
        public string GomrokeMaghsad { get; set; }
        [XmlElement(ElementName = "hamlBeDafeat")]
        public string HamlBeDafeat { get; set; }
        [XmlElement(ElementName = "kalaList")]
        public List<KalaList> KalaList { get; set; }
        [XmlElement(ElementName = "keshvarZinaf")]
        public string KeshvarZinaf { get; set; }
        [XmlElement(ElementName = "mablaghKolProforma")]
        public string MablaghKolProforma { get; set; }
        [XmlElement(ElementName = "malekiatMotaghazi")]
        public string MalekiatMotaghazi { get; set; }
        [XmlElement(ElementName = "nameForoushandeh")]
        public string NameForoushandeh { get; set; }
        [XmlElement(ElementName = "nameMotaghazi")]
        public string NameMotaghazi { get; set; }
        [XmlElement(ElementName = "sabtSefareshType")]
        public string SabtSefareshType { get; set; }
        [XmlElement(ElementName = "shenasehForoushandeh")]
        public string ShenasehForoushandeh { get; set; }
        [XmlElement(ElementName = "shenasehMelliMotaghazi")]
        public string ShenasehMelliMotaghazi { get; set; }
        [XmlElement(ElementName = "shomarehKartBazarganiMotaghazi")]
        public string ShomarehKartBazarganiMotaghazi { get; set; }
        [XmlElement(ElementName = "shomarehMobileMotaghazi")]
        public string ShomarehMobileMotaghazi { get; set; }
        [XmlElement(ElementName = "shomarehProforma")]
        public string ShomarehProforma { get; set; }
        [XmlElement(ElementName = "shomarehSabtSefaresh")]
        public string ShomarehSabtSefaresh { get; set; }
        [XmlElement(ElementName = "tarigheHaml")]
        public string TarigheHaml { get; set; }
        [XmlElement(ElementName = "tarikhEnghezaProforma")]
        public string TarikhEnghezaProforma { get; set; }
        [XmlElement(ElementName = "tarikhProforma")]
        public string TarikhProforma { get; set; }

        //[XmlElement(ElementName = "errorList")]
        //public List<ErrorList> ErrorList { get; set; }
    }

    [XmlRoot(ElementName = "kalaList")]
    public class KalaList
    {
        [XmlElement(ElementName = "mablaghFOB")]
        public string MablaghFOB { get; set; }
        [XmlElement(ElementName = "shomarehTarefeh")]
        public string ShomarehTarefeh { get; set; }
        [XmlElement(ElementName = "tedadOrMeghdar")]
        public string TedadOrMeghdar { get; set; }
        [XmlElement(ElementName = "vahedCode")]
        public string VahedCode { get; set; }
    }

    [XmlRoot(ElementName = "getSabtSefareshByShomarehAbzarPardakhtResponse", Namespace = "http://webservice/")]
    public class GetSabtSefareshByShomarehAbzarPardakhtResponse
    {
        [XmlElement(ElementName = "return", Namespace = "")]
        public Return Return { get; set; }
        [XmlAttribute(AttributeName = "ns2", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Ns2 { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "getSabtSefareshByShomarehAbzarPardakhtResponse", Namespace = "http://webservice/")]
        public GetSabtSefareshByShomarehAbzarPardakhtResponse GetSabtSefareshByShomarehAbzarPardakhtResponse { get; set; }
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

}

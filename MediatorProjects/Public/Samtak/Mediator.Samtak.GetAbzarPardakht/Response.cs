using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Samtak.GetAbzarPardakht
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
        [XmlElement(ElementName = "abzarPardakhtTypeCode")]
        public string AbzarPardakhtTypeCode { get; set; }
        [XmlElement(ElementName = "bankShobehCode")]
        public string BankShobehCode { get; set; }
        [XmlElement(ElementName = "bedounPardakhtOrSanad")]
        public string BedounPardakhtOrSanad { get; set; }
        [XmlElement(ElementName = "bedounTaahod")]
        public string BedounTaahod { get; set; }
        [XmlElement(ElementName = "hadeaghalAsnad")]
        public string HadeaghalAsnad { get; set; }
        [XmlElement(ElementName = "havalehGheyreBanki")]
        public string HavalehGheyreBanki { get; set; }
        [XmlElement(ElementName = "mablaghArzi")]
        public string MablaghArzi { get; set; }
        [XmlElement(ElementName = "nahveyePardakhtList")]
        public NahveyePardakhtList NahveyePardakhtList { get; set; }
        [XmlElement(ElementName = "samtakSwiftKargozarList")]
        public SamtakSwiftKargozarList SamtakSwiftKargozarList { get; set; }
        [XmlElement(ElementName = "sanadList")]
        public SanadList SanadList { get; set; }
        [XmlElement(ElementName = "shenasehParvandeh")]
        public string ShenasehParvandeh { get; set; }
        [XmlElement(ElementName = "shomarehAbzar")]
        public string ShomarehAbzar { get; set; }
        [XmlElement(ElementName = "shomarehSabtSefaresh")]
        public string ShomarehSabtSefaresh { get; set; }
        [XmlElement(ElementName = "tarikhGoshayesh")]
        public string TarikhGoshayesh { get; set; }
        [XmlElement(ElementName = "tarikhSarresid")]
        public string TarikhSarresid { get; set; }
        [XmlElement(ElementName = "vaziyatAbzarCode")]
        public string VaziyatAbzarCode { get; set; }

        //[XmlElement(ElementName = "errorList")]
        //public List<ErrorList> ErrorList { get; set; }
    }
    [XmlRoot(ElementName = "nahveyePardakhtList")]
    public class NahveyePardakhtList
    {
        [XmlElement(ElementName = "mablagh")]
        public string Mablagh { get; set; }
        [XmlElement(ElementName = "mahalTaminArz")]
        public string MahalTaminArz { get; set; }
        [XmlElement(ElementName = "modatBeMah")]
        public string ModatBeMah { get; set; }
        [XmlElement(ElementName = "pardakhtTypeCode")]
        public string PardakhtTypeCode { get; set; }
    }

    [XmlRoot(ElementName = "samtakSwiftKargozarList")]
    public class SamtakSwiftKargozarList
    {
        [XmlElement(ElementName = "kargozarTypeCode")]
        public string KargozarTypeCode { get; set; }
        [XmlElement(ElementName = "swiftCode")]
        public string SwiftCode { get; set; }
    }


    [XmlRoot(ElementName = "sanadList")]
    public class SanadList
    {
        [XmlElement(ElementName = "mablaghBazrasi")]
        public string MablaghBazrasi { get; set; }
        [XmlElement(ElementName = "mablaghFOB")]
        public string MablaghFOB { get; set; }
        [XmlElement(ElementName = "mablaghHaml")]
        public string MablaghHaml { get; set; }
        [XmlElement(ElementName = "mablaghSayer")]
        public string MablaghSayer { get; set; }
        [XmlElement(ElementName = "mablaghTakhfif")]
        public string MablaghTakhfif { get; set; }
        [XmlElement(ElementName = "mablaghTashilat")]
        public string MablaghTashilat { get; set; }
        [XmlElement(ElementName = "shomarehRadif")]
        public string ShomarehRadif { get; set; }
        [XmlElement(ElementName = "tarikhBarnameh")]
        public string TarikhBarnameh { get; set; }
        [XmlElement(ElementName = "tarikhMoameleh")]
        public string TarikhMoameleh { get; set; }
        [XmlElement(ElementName = "tarikhSarresidPardakht")]
        public string TarikhSarresidPardakht { get; set; }
        [XmlElement(ElementName = "vosouli")]
        public string Vosouli { get; set; }
    }

    [XmlRoot(ElementName = "getAbzarPardakhtResponse", Namespace = "http://webservice/")]
    public class GetAbzarPardakhtResponse
    {
        [XmlElement(ElementName = "return", Namespace = "")]
        public Return Return { get; set; }
        [XmlAttribute(AttributeName = "ns2", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Ns2 { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "getAbzarPardakhtResponse", Namespace = "http://webservice/")]
        public GetAbzarPardakhtResponse GetAbzarPardakhtResponse { get; set; }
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

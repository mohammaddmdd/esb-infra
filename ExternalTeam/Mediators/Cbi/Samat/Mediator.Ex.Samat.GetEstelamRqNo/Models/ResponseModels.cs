using System.Xml.Serialization;
using System.Collections.Generic;
using Mediator.Ex.Samat.GetEstelamRqNo.Models.SubModels;

namespace Mediator.Ex.Samat.GetEstelamRqNo.Models
{
    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class OldResponse
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public OldBody Body { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class NewResponse
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public NewBody Body { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class NewBody
    {
        [XmlElement(ElementName = "GetEstelamRqNoResponse", Namespace = "http://tempuri.org/")]
        public GetEstelamRqNoResponse GetEstelamRqNoResponse { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class OldBody
    {
        [XmlElement(ElementName = "GetEstelamRqNoResponse", Namespace = "http://tempuri.org/")]
        public OldGetEstelamRqNoResponse GetEstelamRqNoResponse { get; set; }
    }

    [XmlRoot(ElementName = "EstelamAsliRows", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class EstelamAsliRowsNewResponse
    {
        [XmlElement(ElementName = "EstelamAsliRow", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public List<EstelamAsliRowNewResponse> EstelamAsliRow { get; set; }
    }

    [XmlRoot(ElementName = "EstelamAsliRows", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class EstelamAsliRowsOldResponse
    {
        [XmlElement(ElementName = "EstelamAsliRow", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public List<EstelamAsliRowOldResponse> EstelamAsliRow { get; set; }
    }

    [XmlRoot(ElementName = "GetEstelamRqNoResponse", Namespace = "http://tempuri.org/")]
    public class GetEstelamRqNoResponse
    {
        [XmlElement(ElementName = "GetEstelamRqNoResult", Namespace = "http://tempuri.org/")]
        public GetEstelamRqNoResultNewResponse GetEstelamRqNoResult { get; set; }
    }

    [XmlRoot(ElementName = "GetEstelamRqNoResponse", Namespace = "http://tempuri.org/")]
    public class OldGetEstelamRqNoResponse
    {
        [XmlElement(ElementName = "GetEstelamRqNoResult", Namespace = "http://tempuri.org/")]
        public GetEstelamRqNoResultOldResponse GetEstelamRqNoResult { get; set; }
    }
}
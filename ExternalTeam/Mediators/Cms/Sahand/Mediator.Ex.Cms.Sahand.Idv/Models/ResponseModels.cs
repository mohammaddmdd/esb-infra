using System.Xml.Serialization;
using System.Collections.Generic;
using Mediator.Ex.Cms.Sahand.Idv.Models.SubModels;

namespace Mediator.Ex.Cms.Sahand.Idv.Models
{
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.EMVIdentificationAndVerificationTokenResponseVO")]
    public class Response
    {
        //[XmlElement(ElementName = "rsCode")]
        //public string RsCode { get; set; }
        //[XmlElement(ElementName = "inputData")]
        //public string InputData { get; set; }
        //[XmlElement(ElementName = "message")]
        //public string Message { get; set; }
        //[XmlElement(ElementName = "coreRSCode")]
        //public string CoreRSCode { get; set; }
        //[XmlElement(ElementName = "trace")]
        //public string Trace { get; set; }
        //[XmlElement(ElementName = "tokenRequestorId")]
        //public string TokenRequestorId { get; set; }
        //[XmlElement(ElementName = "tokenUniqueReference")]
        //public string TokenUniqueReference { get; set; }
        //[XmlElement(ElementName = "activationMethods")]
        //public List<ActivationMethodResponse> ActivationMethods { get; set; }
        //[XmlElement(ElementName = "serviceCode")]
        //public long ServiceCode { get; set; }
        //[XmlElement(ElementName = "expireDate")]
        //public string ExpireDate { get; set; }

        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }

        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }

        [XmlElement(ElementName = "message")]
        public string Message { get; set; }

        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }

        [XmlElement(ElementName = "trace")]
        public string Trace { get; set; }

        [XmlElement(ElementName = "identifier")]
        public string Identifier { get; set; }

        [XmlElement(ElementName = "uniqueReference")]
        public string UniqueReference { get; set; }

        [XmlElement(ElementName = "activationMethods")]
        public List<ActivationMethodResponse> ActivationMethods { get; set; }

        [XmlElement(ElementName = "expireDate")]
        public long ExpireDate { get; set; }

        [XmlElement(ElementName = "serviceCode")]
        public long? ServiceCode { get; set; }
    }
}
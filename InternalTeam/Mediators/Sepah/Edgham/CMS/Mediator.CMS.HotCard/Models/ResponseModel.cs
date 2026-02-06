using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Cms;
using System.Xml.Serialization;

namespace Mediator.CMS.HotCard.Models
{

    public class ResponseModel
    {
        [JsonProperty("message")]
        public string Message { get; set; }
        [JsonProperty("serviceRsCode")]
        public int ServiceRsCode { get; set; }
        [JsonProperty("serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }
       
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.ResponseVO")]
    public class ResponseVO : CmsBaseResponseObject
    {
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
    }
}

 

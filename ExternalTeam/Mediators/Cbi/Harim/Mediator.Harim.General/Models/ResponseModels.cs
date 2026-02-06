using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Harim.General.Shares;
using Newtonsoft.Json;
using System.Xml.Linq;

namespace Mediator.Harim.General.Models
{
    public class XmlResponse
    {
        public string DataValidUntilTimestamp { get; set; }
        public string MobileNumber { get; set; }
        public string InputData { get; set; }
        public string Message { get; set; }
        public string RsCode { get; set; }
        public string Code { get; set; }

        public static XmlResponse Create(XElement xmlElementResponse)
        {
            if (xmlElementResponse == null) return null;
            return new XmlResponse()
            {
                Code = xmlElementResponse.GetXmlPropValue(MediatorConst.Code),
                DataValidUntilTimestamp = xmlElementResponse.GetXmlPropValue(MediatorConst.DataValidUntilTimestamp),
                InputData = xmlElementResponse.GetXmlPropValue(MediatorConst.InputData),
                RsCode = xmlElementResponse.GetXmlPropValue(MediatorConst.RsCode),
                MobileNumber = xmlElementResponse.GetXmlPropValue(MediatorConst.MobileNumber),
                Message = xmlElementResponse.GetXmlPropValue(MediatorConst.Message)
            };
        }
    }

    public class HarimResponse
    {
        [JsonProperty("status")]
        public string Status { get; set; }
    }
    public class CmsQueueResponse
    {
        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("serviceRsCode")]
        public long? ServiceRsCode { get; set; }

        [JsonProperty("serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }

        [JsonProperty("mobileNumber")]
        public string MobileNumber { get; set; }

        [JsonProperty("dataValidUntilTimestamp")]
        public string DataValidUntilTimestamp { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }
    }
}

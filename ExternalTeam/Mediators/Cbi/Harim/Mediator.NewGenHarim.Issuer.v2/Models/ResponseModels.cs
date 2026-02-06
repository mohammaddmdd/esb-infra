using ServiceBus.ApiGateway.Core.Business.Mediator;
using Newtonsoft.Json;
using System.Xml.Linq;

namespace Mediator.NewGenHarim.Issuer.v2.Models
{
    public class Response
    {
        public string DataValidUntilTimestamp { get; set; }
        public string MobileNumber { get; set; }
        public string InputData { get; set; }
        public string RsCode { get; set; }
        public static Response Set(XElement xmlElement)
        {
            if (xmlElement == null)
                return null;

            return new Response()
            {
                DataValidUntilTimestamp = xmlElement.GetXmlPropValue("dataValidUntilTimestamp"),
                MobileNumber = xmlElement.GetXmlPropValue("mobileNumber"),
                InputData = xmlElement.GetXmlPropValue("inputData"),
                RsCode = xmlElement.GetXmlPropValue("rsCode")
            };
        }
    }

    public class CmsQueueResponse : Response
    {
        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("serviceRsCode")]
        public long? ServiceRsCode { get; set; }

        [JsonProperty("serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }
    }
}

using System.Xml.Linq;
using Mediator.Harim.General.v2.Shares;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Harim.General.v2.Models
{
    public class HarimResponse
    {
        public string status { get; set; }
    }

    public class XmlResponse
    {
        public string DataValidUntilTimestamp { get; set; }
        public string MobileNumber { get; set; }
        public string InputData { get; set; }
        public string RsCode { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }

        public static XmlResponse Create(XElement xmlElementResponse)
        {
            if (xmlElementResponse == null) return null;
            return new XmlResponse()
            {
                Code = xmlElementResponse.GetXmlPropValue(GenerateOtpConst.Code),
                DataValidUntilTimestamp = xmlElementResponse.GetXmlPropValue(GenerateOtpConst.DataValidUntilTimestamp),
                InputData = xmlElementResponse.GetXmlPropValue(GenerateOtpConst.InputData),
                RsCode = xmlElementResponse.GetXmlPropValue(GenerateOtpConst.RsCode),
                MobileNumber = xmlElementResponse.GetXmlPropValue(GenerateOtpConst.mobileNumber),
                Message=xmlElementResponse.GetXmlPropValue(GenerateOtpConst.Message)
            };
        }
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

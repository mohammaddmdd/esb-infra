using System;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
namespace ServiceBus.ApiGateway.Core.Business.Cms
{
    public class CmsBaseResponseObject :ICmsBaseResponseObject
    {
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }

        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        public  async Task<String> CmsRscodeKeyGenerator()
        {
            return this.RsCode + "-" + this.InputData;
        }
    }
}

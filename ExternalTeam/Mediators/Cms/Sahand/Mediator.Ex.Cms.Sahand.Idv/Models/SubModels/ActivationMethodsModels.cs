using Newtonsoft.Json;
using System.Xml.Serialization;

namespace Mediator.Ex.Cms.Sahand.Idv.Models.SubModels
{
    [XmlRoot(ElementName = "activationMethods")]
    public class ActivationMethodResponse
    {
        [XmlElement(ElementName = "type")]
        public string Type { get; set; }
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }
    }

    public class ActivationMethodResult
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }
        public static ActivationMethodResult Set(ActivationMethodResponse activation)
        {
            if (activation == null)
                return null;
            return new ActivationMethodResult
            {
                Type = activation.Type,
                Value = activation.Value.Substring(0, 4) + "*****" + activation.Value.Substring(activation.Value.Length - 2, 2)
            };
        }
    }
}
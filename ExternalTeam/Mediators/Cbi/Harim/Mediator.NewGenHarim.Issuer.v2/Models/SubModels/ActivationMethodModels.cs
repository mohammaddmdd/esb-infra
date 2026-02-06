using Newtonsoft.Json;

namespace Mediator.NewGenHarim.Issuer.v2.Models.SubModels
{
    public class ActivationMethod
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }

        public static ActivationMethod Set(string type, string value)
        {
            return new ActivationMethod()
            {
                Type = type,
                Value = value
            };
        }
    }
}

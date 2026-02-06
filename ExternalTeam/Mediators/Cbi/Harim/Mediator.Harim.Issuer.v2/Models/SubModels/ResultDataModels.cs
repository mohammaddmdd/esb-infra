using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Harim.Issuer.v2.Models.SubModels
{
    public class ResultData
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("correlationId")]
        public string CorrelationId { get; set; }

        [JsonProperty("dataValidUntilTimestamp")]
        public string DataValidUntilTimestamp { get; set; }

        [JsonProperty("activationMethods")]
        public List<ActivationMethod> ActivationMethods { get; set; }

        public static ResultData Set(string trace, string correlationId, string dataValidUntilTimestamp, string type, string value)
        {
            return new ResultData()
            {
                Trace = trace,
                CorrelationId = correlationId,
                ActivationMethods = new List<ActivationMethod>
                                    {
                                         ActivationMethod.Set(type, value)
                                    },
                DataValidUntilTimestamp = dataValidUntilTimestamp
            };
        }
    }
}

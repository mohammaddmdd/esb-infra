using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Sahand.Provisioning.Models.SubModels
{
    public class SuccessResponseResult
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("tokenRequestorId")]
        public string TokenRequestorId { get; set; }

        [JsonProperty("correlationId")]
        public string CorrelationId { get; set; }

        [JsonProperty("tokenUniqueReference")]
        public string TokenUniqueReference { get; set; }

        [JsonProperty("encProvisioningData")]
        public DigitalEnvelope ProvisioningData { get; set; }

        [JsonProperty("activationMethods")]
        public List<ActivationMethodResponse> ActivationMethods { get; set; }

        [JsonProperty("cardInfoMetaData")]
        public CardInfoMetaDataResponse CardInfoMetaData { get; set; }

        [JsonProperty("dataValidUntilTimestamp")]
        public string DataValidUntilTimestamp { get; set; }

        [JsonProperty("nextSessionKey")]
        public string NextSessionKey { get; set; }

        [JsonProperty("issuer")]
        public long? Issuer { get; set; }

        [JsonProperty("cardProduct")]
        public long? CardProduct { get; set; }
    }

    public class FailedResponseResult
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("param")]
        public string Param { get; set; }

        [JsonProperty("values")]
        public List<object> Values { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }
}

using Newtonsoft.Json;
using System;

namespace Mediator.Ex.Hoda.GetData.Models
{
    public class Response
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("payLoad")]
        public PayLoad PayLoad { get; set; }
    }

    public class PayLoad
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("family")]
        public string Family { get; set; }

        [JsonProperty("nin")]
        public long? Nin { get; set; }

        [JsonProperty("fatherName")]
        public string FatherName { get; set; }

        [JsonProperty("alive")]
        public int? Alive { get; set; }

        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("birthdate")]
        public long? Birthdate { get; set; }

        [JsonProperty("gender")]
        public int? Gender { get; set; }

        [JsonProperty("mobile")]
        public string Mobile { get; set; }

        [JsonProperty("identityAssertion")]
        public string IdentityAssertion { get; set; }
    }
}

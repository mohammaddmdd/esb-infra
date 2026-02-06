using System.Collections.Generic;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Cms.Sahand.SendActivationCode.Models
{
   public class SuccessResultData
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("tokenRequestorId")]
        public string TokenRequestorId { get; set; }

        [JsonProperty("tokenUniqueReference")]
        public string TokenUniqueReference { get; set; }

        public static SuccessResultData Create(Response response)
        {
            return new SuccessResultData
            {
                TokenRequestorId = response.Identifier,
                TokenUniqueReference = response.UniqueReference,
                Trace = response.Trace.ToString()
            };
        }
    }

    public class UnSuccessResultData
    {
         [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("param")]
        public string Param { get; set; }

        [JsonProperty("values")]
        public List<object> Values { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        public static UnSuccessResultData Set(string rsCode, string description, string propertyName, object value = null)
        {
            return new UnSuccessResultData
            {
                Code = rsCode,
                Description = description,
                Param = propertyName,
                Values = value == null ? null : new List<object> { value }
            };
        }
    }
}

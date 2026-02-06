using Mediator.Harim.Issuer.v2.Wrapper.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Harim.Issuer.v2.Wrapper.Models
{
    public class SuccessResult
    {
        [JsonProperty("status")]
        public long Status { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
        [JsonProperty("result")]
        public ResultData Result { get; set; }

        public static SuccessResult Set(long status, string description, string trace, string correlationId, string dataValidUntilTimestamp, string type, string value)
        {
            return new SuccessResult()
            {
                Status = status,
                Description = description,
                Result = ResultData.Set(trace, correlationId, dataValidUntilTimestamp, type, value)
            };
        }
    }
}

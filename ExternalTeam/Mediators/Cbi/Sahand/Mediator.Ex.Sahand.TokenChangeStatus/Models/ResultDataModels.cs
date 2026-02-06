using Mediator.Ex.Sahand.TokenChangeStatus.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sahand.TokenChangeStatus.Models
{
    public partial class ResultData
    {
        [JsonProperty("Trace")]
        public string Trace { get; set; }
    }

    public class SuccessResultData : ResultData
    {
        [JsonProperty("TokenRequestorId")]
        public string TokenRequestorId { get; set; }

        [JsonProperty("TokenUniqueReference")]
        public string TokenUniqueReference { get; set; }

        public static ResultData CreateSuccessResult(SahandSuccessResponseResult result)
        {
            if (result == null) return null;

            return new SuccessResultData
            {
                Trace = result.Trace,
                TokenRequestorId = result.TokenRequestorId,
                TokenUniqueReference = result.TokenUniqueReference
            };
        }
    }

    public class UnsuccessResultData : ResultData
    {
        public static ResultData CreateUnsuccessResult(string trace) => new ResultData { Trace = trace };
    }
}

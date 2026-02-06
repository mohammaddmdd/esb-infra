using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.DepositPodSignList.Models.ResponseModels
{
    public class ResponseBusinessRelationWithDeposit
    {
        [JsonProperty("businessRelationWithDepositPersian")]
        public string BusinessRelationWithDepositPersian { get; set; }

        [JsonProperty("businessRelationWithDepositEnglish")]
        public string BusinessRelationWithDepositEnglish { get; set; }
    }
}

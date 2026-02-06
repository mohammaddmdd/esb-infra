using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.TavanirBranch.Result.Models.ResultTavanirBranchInfoModels
{
    public class ResultTavanirBranchInfoResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultTavanirBranchInfoProvider Result { get; set; }


    }
}

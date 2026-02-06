using Mediator.Dgt.Pod.Podium.TavanirBranch.Result.Models.ResultTavanirLastBillImageModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.TavanirBranch.Result.Models.ResultTavanirBranchInfoModels
{
    public class ResultTavanirLastBillImageResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultTavanirLastBillImageProvider Result { get; set; }


    }
}

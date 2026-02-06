using Mediator.Dgt.Pod.Podium.GetLastConscriptStatus.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.GetLastConscriptStatus.Models.ResultModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.GetLastConscriptStatus.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultConscriptStatus Result { get; set; }        


        public static ResultData Create(Response data, ResponseConscriptStatus innerData)
        {
            if (data == null)
                return null;

            return new ResultData
            {
                Count = data.Count,
                Ott = data.Ott,
                ReferenceNumber = data.ReferenceNumber,
                Result = ResultConscriptStatus.Create(innerData)                
            };
        }
    }
}


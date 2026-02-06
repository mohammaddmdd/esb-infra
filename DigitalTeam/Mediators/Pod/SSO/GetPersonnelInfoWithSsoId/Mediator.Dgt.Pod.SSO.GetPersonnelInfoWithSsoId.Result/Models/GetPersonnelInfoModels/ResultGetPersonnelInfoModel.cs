using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.GetPersonnelInfoWithSsoId.Result.Models.GetPersonnelInfoModels
{
    public class GetPersonnelInfoResult
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<GetPersonnelInfoResultData> ResultData { get; set; }
    }
}
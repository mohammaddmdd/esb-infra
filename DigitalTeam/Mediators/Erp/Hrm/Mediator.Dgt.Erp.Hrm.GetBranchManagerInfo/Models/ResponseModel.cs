using Mediator.Dgt.Erp.Hrm.GetBranchManagerInfo.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Erp.Hrm.GetBranchManagerInfo.Models;

public class Response
{
    [JsonProperty("success")]
    public bool? Success { get; set; }

    [JsonProperty("data")]
    public List<ResponseBranchManagerInfo> Data { get; set; }

    [JsonProperty("message")]
    public string Message { get; set; }

    [JsonProperty("logIdentity")]
    public string LogIdentity { get; set; }
    
}
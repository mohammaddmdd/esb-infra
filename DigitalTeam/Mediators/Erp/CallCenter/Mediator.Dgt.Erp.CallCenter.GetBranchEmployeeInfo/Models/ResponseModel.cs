using Mediator.Dgt.Erp.CallCenter.GetBranchEmployeeInfo.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Erp.CallCenter.GetBranchEmployeeInfo.Models;

public class Response
{
    [JsonProperty("success")]
    public bool? Success { get; set; }

    [JsonProperty("data")]
    public List<ResponseCallCenterEmployeeInfo> Data { get; set; }

    [JsonProperty("message")]
    public string Message { get; set; }

    [JsonProperty("logIdentity")]
    public string LogIdentity { get; set; }
    
}
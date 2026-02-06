

using Newtonsoft.Json;

namespace Mediator.Dgt.Erp.Hrm.GetBranchManagerInfo.Models;

public class InputRequest
{
    /// <summary>
    /// کد شعبه
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    public long BranchCode { get; set; }

}

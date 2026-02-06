using Newtonsoft.Json;

namespace Mediator.Dgt.Erp.Hrm.GetBranchManagerInfo.Models;

internal class OutputRequest
{
    [JsonProperty("branchCode")]
    public long BranchCode { get; set; }

    /// <summary>
    /// OutputModels : BranchCode => branchCode
    /// </summary>
    public static OutputRequest Create(InputRequest data)
    {
        if (data == null)
            return null;

        return new OutputRequest
        {
            BranchCode = data.BranchCode
        };
    }
}
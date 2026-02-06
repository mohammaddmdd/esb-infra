using Newtonsoft.Json;

namespace Mediator.Dgt.Erp.CallCenter.GetBranchEmployeeInfo.Models;

internal class OutputRequest
{
    [JsonProperty("nationalCardCode")]
    public string NationalCardCode { get; set; }

    /// <summary>
    /// OutputModels : nationalCardCode => NationalCode
    /// </summary>
    public static OutputRequest Create(InputRequest data)
    {
        if (data == null)
            return null;

        return new OutputRequest
        {
            NationalCardCode = data.NationalCode
        };
    }
}
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Erp.CallCenter.GetBranchEmployeeInfo.Models;

public class InputRequest
{
    /// <summary>
    /// کد ملی
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1038;Length(10:10)=>1114")]
    public string NationalCode { get; set; }

}

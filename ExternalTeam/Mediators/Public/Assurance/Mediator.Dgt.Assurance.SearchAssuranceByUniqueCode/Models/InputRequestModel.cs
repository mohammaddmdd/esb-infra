using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;
namespace Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models
{
    public class InputRequest
    {
        [Description("شماره یکتا بیمه مرکزی مندرج روی بیمه نامه	")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string UniqueCode { get; set; }
    }
}

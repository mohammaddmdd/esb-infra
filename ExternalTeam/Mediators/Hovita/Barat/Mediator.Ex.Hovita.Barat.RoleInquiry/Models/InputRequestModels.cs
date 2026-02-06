using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.RoleInquiry.Models;

public interface IRequestBody { }
public class InputRequest : IRequestBody
{
    [Description("شناسه يکتای برات")]
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string DraftId { get; set; }

    
    [Description("شماره/شناسه ملی فرد")]
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string NationalNumber { get; set; }

    [Description("رشته ی شامل اطلاعات کارگزار")]
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string ClientInfo { get; set; }
}

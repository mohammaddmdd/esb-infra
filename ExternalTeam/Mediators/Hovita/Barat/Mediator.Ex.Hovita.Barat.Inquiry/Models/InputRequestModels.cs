using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.Inquiry.Models;

public interface IRequestBody { }
public class InputRequest : IRequestBody
{
    [Description("شناسه يکتای برات")]
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string DraftId { get; set; }

    
    [Description("شماره/شناسه ملی برات كش")]
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string IssuerNN { get; set; }

    [Description("رشته ی شامل اطلاعات کارگزار")]
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string ClientInfo { get; set; }
}

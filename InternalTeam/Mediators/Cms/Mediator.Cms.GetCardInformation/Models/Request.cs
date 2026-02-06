using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Cms.GetCardInformation.Models
{
    public interface IRequestBody { }
    public class Request : IRequestBody
    {
        [Description("شماره کارت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")]
        public string CardNumber { get; set; }
    }
}

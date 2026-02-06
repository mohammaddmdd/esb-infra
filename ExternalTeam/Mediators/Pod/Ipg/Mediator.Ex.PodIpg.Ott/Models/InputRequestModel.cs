using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.PodIpg.Ott.Interfaces;

namespace Mediator.Ex.PodIpg.Ott.Models
{
    /// <summary>
    /// This class (Actually Inpure) will use it's input to set it's token property be cautious
    /// </summary>
    public class InputRequest:IInputRequest
    {
        [Description("توکن")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Token { get; set; }
    }

}

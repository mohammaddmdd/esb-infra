using Newtonsoft.Json;

namespace Mediator.Ex.Irma.Proxy.Models.SubModels
{
    public class BaseIrmaTableInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public int Operation { get; set; }
    }
}

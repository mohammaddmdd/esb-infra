using Newtonsoft.Json;

namespace Mediator.In.ModernBanking.CancelInstance.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        public int InstanceId { get; set; }
    }
}


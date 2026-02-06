using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.ModernBanking.GetSingleInstance.Models
{
    public interface IRequestBody { }

    public class InputRequestTestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        public int InstanceId { get; set; }
    }
}
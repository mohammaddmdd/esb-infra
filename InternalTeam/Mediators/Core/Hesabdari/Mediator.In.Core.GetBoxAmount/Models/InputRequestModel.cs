using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.GetBoxAmount.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string BranchId { get; set; }

        public string PersonnelCode { get; set; }

        public string CurrencyId { get; set; }

        public bool? BoxOpen { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long FirstResult { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long MaxResult { get; set; }

       public string BoxAccountOpen { get; set; }
    }
}

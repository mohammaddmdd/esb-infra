using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.GetAllInstallmentStatusLoanFile.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string FileNumber { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string FirstInstallmentIndex { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string MaxInstallmentCount { get; set; }

    }
}

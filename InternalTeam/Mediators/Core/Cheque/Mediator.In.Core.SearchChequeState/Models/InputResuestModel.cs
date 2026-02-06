using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.SearchChequeState.Models
{
    public interface IRequestBody { }

    public class InputRequestModel: IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString=>1038")]
        public string NationalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string SayadId { get; set; }

        public int FirstIndex { get; set; }

        public int RequestCount { get; set; } = 7;

        public bool? Ascension { get; set; }
        public string BankCode { get; set; }
        public string ChequeNumber { get; set; }
        public string ChequeDate { get; set; }
        public string ChequeAmount { get; set; }
        public string ChequeState { get; set; }
    }
}

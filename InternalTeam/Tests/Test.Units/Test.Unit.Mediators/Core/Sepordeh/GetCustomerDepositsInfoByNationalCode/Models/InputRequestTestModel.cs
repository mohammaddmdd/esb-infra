using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Core.Sepordeh.GetCustomerDepositsInfoByNationalCode.Models
{
    public interface IRequestBody { }

    public class InputRequestTestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString=>1038")]
        public string NationalCode { get; set; }
    }
}
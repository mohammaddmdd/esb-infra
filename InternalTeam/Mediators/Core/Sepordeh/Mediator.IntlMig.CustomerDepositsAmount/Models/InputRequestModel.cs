using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.IntlMig.CustomerDepositsAmount.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [Description("شماره حساب")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DepositNumber { get; set; }

        public string SwiftCode { get; set; }
    }
}
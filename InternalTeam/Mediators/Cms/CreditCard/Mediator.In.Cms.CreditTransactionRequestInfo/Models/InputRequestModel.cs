using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
namespace Mediator.In.Cms.CreditTransactionRequestInfo.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شماره مرجع
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionRefNumber { get; set; }
    }
}

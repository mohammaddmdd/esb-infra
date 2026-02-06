using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Insurance.SodoorShakhsSales.Models
{
    public class InputRequestTest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string PaymentId { get; set; }
        public int DestCommandID { get; set; }
        public string CardNumber { get; set; }
        public string BillIdentificationArg { get; set; }
        public string PaymentIdentificationArg { get; set; }
        public string Terminal { get; set; }
        public string TransactionId { get; set; }
        public decimal Amount { get; set; }
    }
}

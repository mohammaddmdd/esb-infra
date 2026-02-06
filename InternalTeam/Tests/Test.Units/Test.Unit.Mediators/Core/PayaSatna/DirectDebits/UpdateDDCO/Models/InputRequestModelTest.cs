using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Core.PayaSatna.DirectDebits.UpdateDDCO.Models
{
    public interface IRequestBody { }

    public class InputRequestModelTest : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string EndToEndId { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string PreNotificationDate { get; set; }
        public string PreNotificationId { get; set; }
        public string PurposeCode { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string RequestCollectionDate { get; set; }
        public string AdditionalInformation { get; set; }
        public string Amount { get; set; }
        public string TransferMoneyBillNumber { get; set; }
    }
}

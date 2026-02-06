using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.UpdateDDCO.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string EndToEndId { get; set; }
        public string PreNotificationDate { get; set; }
        public string PreNotificationId { get; set; }
        public string PurposeCode { get; set; }
        public string RequestCollectionDate { get; set; }
        public string AdditionalInformation { get; set; }
        public string Amount { get; set; }
        public string TransferMoneyBillNumber { get; set; }

    }
}


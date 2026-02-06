using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.SearchDDCO.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string MandateRequestId { get; set; }
        
        public string FileUniqueIdentifier { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string FromRegDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string ToRegDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string FromDueDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string ToDueDate { get; set; }
        
        public string PreNotificationId { get; set; }
        
        public string EndToEndId { get; set; }
        
        public string CreditorIban { get; set; }
        
        public string DebtorIban { get; set; }
        
        public string AmountFrom { get; set; }
        
        public string AmountTo { get; set; }
        
        public string DebtorBank { get; set; }
        
        public string State { get; set; }
        
        public string CustomerNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string FirstIndex { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string MaxResult { get; set; }
    }
}
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Barat.BankTransferCode.Models.SubModels
{
    public class CurrentOwnerInput
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ShahabId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string NationalIdNumber { get; set; }
        
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CustomerType { get; set; }
       
    }

    public class CurrentOwnerOutput
    {
        [JsonProperty("shahabId", Order = 1, NullValueHandling = NullValueHandling.Ignore)]
        public string ShahabId { get; set; }

        [JsonProperty("nationalIdNumber", Order = 2, NullValueHandling = NullValueHandling.Ignore)]
        public string NationalIdNumber { get; set; }

        [JsonProperty("customerType", Order = 3, NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerType { get; set; }


        public static CurrentOwnerOutput Create(CurrentOwnerInput owner)
        {
            if (owner is null)
                return null;

            return new CurrentOwnerOutput
            {
                ShahabId = owner.ShahabId,
                NationalIdNumber = owner.NationalIdNumber,
                CustomerType = owner.CustomerType                
            };
        }
    }
}

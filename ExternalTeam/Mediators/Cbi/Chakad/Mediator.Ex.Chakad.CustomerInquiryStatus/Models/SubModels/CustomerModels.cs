using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Ex.Chakad.CustomerInquiryStatus.Models.SubModels
{
    public class CustomerInputRequest
    {
        [Description("شماره شهاب مشتری")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(16:16)=>1114")]
        public string ShahabId { get; set; }
        
        [Description("کد شناسایی مشتری")]
        [JsonProperty(Required =Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;")]
        public string IdCode { get; set; }
        
        [Description("نوع کد شناسایی")]
        [JsonProperty(Required =Required.Always)]        
        public int IdType { get; set; }
    }

    public class CustomerOutputRequest
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        internal static CustomerOutputRequest Set(CustomerInputRequest input)
        {
            if (input == null) return null;

            return new CustomerOutputRequest
            {
                ShahabId=input.ShahabId,
                IdCode = input.IdCode,
                IdType=input.IdType
            };
        }
    }
}

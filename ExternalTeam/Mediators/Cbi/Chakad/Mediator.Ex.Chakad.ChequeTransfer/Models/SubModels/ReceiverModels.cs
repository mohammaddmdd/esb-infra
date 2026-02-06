using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Chakad.ChequeTransfer.Models.SubModels
{
    public class ReceiverInputRequest
    {
        [Description("نام دریافت کننده چک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:250)=>1114")]
        public string Name { get; set; }

        [Description("کد شهاب دریافت کننده")]
        [JsonConverter(typeof(ESBJsonConverter), "Length(16:16)=>1114")]
        public string ShahabId { get; set; }

        [Description("کد شناسایی دریافت کننده")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [Description("نوع کد شناسایی")]
        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }
    }

    public class ReceiverOutputRequest
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        internal static ReceiverOutputRequest Create(ReceiverInputRequest receiver)
        {
            if (receiver == null) return null;
            return new ReceiverOutputRequest
            {
                ShahabId = receiver.ShahabId,
                IdCode = receiver.IdCode,
                IdType = receiver.IdType,
                Name = receiver.Name
            };
        }
    }
}

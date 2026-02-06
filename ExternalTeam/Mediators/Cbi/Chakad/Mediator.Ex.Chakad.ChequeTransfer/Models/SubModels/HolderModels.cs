using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Chakad.ChequeTransfer.Models.SubModels
{
    public class HolderInputRequest
    {
        [Description("کد شهاب دارنده چک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(16:16)=>1114")]
        public string ShahabId { get; set; }


        [Description("کد شناسایی دارنده چک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }


        [Description("نوع کد شناسایی")]
        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }
    }
    public class HolderOutputRequest
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        public static HolderOutputRequest Create(HolderInputRequest holder)
        {
            if (holder == null)
                return null;
            return new HolderOutputRequest
            {
                IdCode = holder.IdCode,
                IdType = holder.IdType,
                ShahabId = holder.ShahabId
            };
        }
    }
}

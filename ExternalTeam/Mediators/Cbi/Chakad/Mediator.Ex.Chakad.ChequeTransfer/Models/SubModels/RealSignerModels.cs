using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Chakad.ChequeTransfer.Models.SubModels
{
    public class RealSignerInputRequest
    {
        [Description("کد شهاب مشتری امضا کننده")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(16:16)=>1114")]
        public string ShahabId { get; set; }

        [Description("کد شناسایی امضاء کننده")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [Description("نوع کد شناسایی")]
        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }
    }

    public class RealSignerOutputRequest
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        internal static RealSignerOutputRequest Create(RealSignerInputRequest signer)
        {
            if (signer == null)
                return null;
            return new RealSignerOutputRequest
            {
                IdCode = signer.IdCode,
                IdType = signer.IdType,
                ShahabId = signer.ShahabId
            };
        }
    }
}

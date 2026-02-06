using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Chakad.ChequeBlock.Models.SubModels
{
    public class BlockerInputRequest
    {
        [Description("شماره شهاب مسدودکننده")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(16:16)=>1114")]
        public string ShahabId { get; set; }

        [Description("کد شناسایی مسدودکننده")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [Description("نوع کد شناسایی")]
        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }
    }

    public class BlockerOutputRequest
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }
        internal static BlockerOutputRequest Create(BlockerInputRequest blocker)
        {
            if (blocker == null) return null;
            return new BlockerOutputRequest
            {
                IdCode = blocker.IdCode,
                IdType = blocker.IdType,
                ShahabId=blocker.ShahabId
            };
        }
    }
}
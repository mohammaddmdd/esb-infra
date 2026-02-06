using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Chakad.ChequeBlock.Models.SubModels
{
    public class BlockerAgentInputRequest
    {
        [Description("شماره شهاب امضاء کننده مسدودی چک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(16:16)=>1114")]
        public string ShahabId { get; set; }

        [Description("کد شناسایی امضاء کننده مسدودی چک مشتری")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [Description("نوع کد شناسایی امضاء کننده")]
        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }
    }
    public class BlockerAgentOutputRequest
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }
        internal static BlockerAgentOutputRequest Create(BlockerAgentInputRequest blockerAgent)
        {
            if (blockerAgent == null) return null;
            return new BlockerAgentOutputRequest
            {
                IdCode = blockerAgent.IdCode,
                IdType = blockerAgent.IdType,
                ShahabId = blockerAgent.ShahabId
            };
        }
    }
}
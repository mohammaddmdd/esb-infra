using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Chakad.ChequeBlock.Models.SubModels
{
    public class BlockChequeInputRequest
    {
        [Description("شناسه صیاد چک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:16)=>1114")]
        public string SayadId { get; set; }

        [Description("مشخصات صاحب چک")]
        [JsonProperty(Required = Required.Always)]
        public BlockerInputRequest Blocker { get; set; }

        public BlockerAgentInputRequest BlockerAgent { get; set; }

        [Description("تاریخ ارسال درخواست")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;NumericString=>1194;Length(14:14)=>1114;PDateTime(yyyyMMddHHmmss)=>1207")]
        public string RequestDate { get; set; }

        [Description("کد علت مسدودی")]
        public string ReasonCode { get; set; }

        [Description("شماره نامه قضایی برای مسدودی چک")]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:50)=>1114")]
        public string LetterNumber { get; set; }

        [Description("تاریخ نامه قضایی برای مسدودی چک")]
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194;Length(8:8)=>1114;PDateTime(yyyyMMdd)=>1207")]
        public string LetterDate { get; set; }
    }
    public class BlockChequeOutputRequest
    {
        [JsonProperty("sayadId")]
        public string SayadId { get; set; }

        [JsonProperty("blocker")]
        public BlockerOutputRequest Blocker { get; set; }

        [JsonProperty("blockerAgent")]
        public BlockerAgentOutputRequest BlockerAgent { get; set; }

        [JsonProperty("requestDate")]
        public string RequestDate { get; set; }

        [JsonProperty("reasonCode")]
        public string ReasonCode { get; set; }

        [JsonProperty("letterNumber")]
        public string LetterNumber { get; set; }

        [JsonProperty("letterDate")]
        public string LetterDate { get; set; }

        internal static BlockChequeOutputRequest Create(BlockChequeInputRequest blockCheque)
        {
            if (blockCheque == null) return null;
            return new BlockChequeOutputRequest
            {
                Blocker = BlockerOutputRequest.Create(blockCheque.Blocker),
                BlockerAgent = BlockerAgentOutputRequest.Create(blockCheque.BlockerAgent),
                LetterDate = blockCheque.LetterDate,
                LetterNumber = blockCheque.LetterNumber,
                ReasonCode = blockCheque.ReasonCode,
                RequestDate = blockCheque.RequestDate,
                SayadId = blockCheque.SayadId
            };
        }
    }
}

using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Chakad.ChequeUnBlock.Models.SubModels
{
    public class UnblockChequeInputRequest
    {

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:16)=>1114")]
        public string SayadId { get; set; }

        public UnblockerAgentInputRequest UnblockerAgent { get; set; }

        [JsonProperty(Required = Required.Always)]
        public UnblockerInputRequest Unblocker { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(14:14)=>1114;NumericString=>1194;NonEmptyString=>1313;PDateTime(yyyyMMddHHmmss)=>1207")]
        public string RequestDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:50)=>1114")]
        public string LetterNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(8:8)=>1114;NumericString=>1194;PDateTime(yyyyMMdd)=>1207")]
        public string LetterDate { get; set; }
    }

    public class UnblockChequeOutputRequest
    {
        [JsonProperty("sayadId")]
        public string SayadId { get; set; }

        [JsonProperty("unblockerAgent")]
        public UnblockerAgentOutputRequest UnblockerAgent { get; set; }

        [JsonProperty("unblocker")]
        public UnblockerOutputRequest Unblocker { get; set; }

        [JsonProperty("requestDate")]
        public string RequestDate { get; set; }

        [JsonProperty("letterNumber")]
        public string LetterNumber { get; set; }

        [JsonProperty("letterDate")]
        public string LetterDate { get; set; }

        public static UnblockChequeOutputRequest Set(UnblockChequeInputRequest unBlockChequeInput)
        {
            if (unBlockChequeInput == null) return null;

            return new UnblockChequeOutputRequest
            {
                LetterDate = unBlockChequeInput.LetterDate,
                LetterNumber = unBlockChequeInput.LetterNumber,
                RequestDate = unBlockChequeInput.RequestDate,
                SayadId = unBlockChequeInput.SayadId,
                Unblocker = UnblockerOutputRequest.Set(unBlockChequeInput.Unblocker),
                UnblockerAgent = UnblockerAgentOutputRequest.Set(unBlockChequeInput.UnblockerAgent)
            };
        }
    }
}

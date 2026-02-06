using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Models.SubModels
{
    public class UnblockChequeInputRequestTest
    {

        public string SayadId { get; set; }
        public UnblockerAgentInputRequestTest UnblockerAgent { get; set; }
        public UnblockerInputRequestTest Unblocker { get; set; }
        public string RequestDate { get; set; }
        public string LetterNumber { get; set; }
        public string LetterDate { get; set; }
    }

    public class UnblockChequeOutputRequestTest
    {
        [JsonProperty("sayadId")]
        public string SayadId { get; set; }

        [JsonProperty("unblockerAgent")]
        public UnblockerAgentOutputRequestTest UnblockerAgent { get; set; }

        [JsonProperty("unblocker")]
        public UnblockerOutputRequestTest Unblocker { get; set; }

        [JsonProperty("requestDate")]
        public string RequestDate { get; set; }

        [JsonProperty("letterNumber")]
        public string LetterNumber { get; set; }

        [JsonProperty("letterDate")]
        public string LetterDate { get; set; }

        public static UnblockChequeOutputRequestTest Set(UnblockChequeInputRequestTest unBlockChequeInput) {
            if (unBlockChequeInput == null) return null;

            return new UnblockChequeOutputRequestTest
            {
                LetterDate = unBlockChequeInput.LetterDate,
                LetterNumber = unBlockChequeInput.LetterNumber,
                RequestDate = unBlockChequeInput.RequestDate,
                SayadId = unBlockChequeInput.SayadId,
                Unblocker = UnblockerOutputRequestTest.Set(unBlockChequeInput.Unblocker),
                UnblockerAgent = UnblockerAgentOutputRequestTest.Set(unBlockChequeInput.UnblockerAgent)
            };
        }
    }
}

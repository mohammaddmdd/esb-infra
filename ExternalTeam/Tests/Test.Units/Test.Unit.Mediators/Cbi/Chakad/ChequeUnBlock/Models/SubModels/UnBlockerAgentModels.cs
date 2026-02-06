using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Models.SubModels
{
    public class UnblockerAgentInputRequestTest
    {
        public string ShahabId { get; set; }
        public string IdCode { get; set; }
        public int IdType { get; set; }
    }

    public class UnblockerAgentOutputRequestTest
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        public static UnblockerAgentOutputRequestTest Set(UnblockerAgentInputRequestTest unBlockerAgentInput)
        {
            if (unBlockerAgentInput == null) return null;

            return new UnblockerAgentOutputRequestTest
            {
                ShahabId = unBlockerAgentInput.ShahabId,
                IdCode = unBlockerAgentInput.IdCode,
                IdType = unBlockerAgentInput.IdType,
            };
        }
    }
}

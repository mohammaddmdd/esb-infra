using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Models.SubModels
{
    public class UnblockerInputRequestTest
    {
        public string ShahabId { get; set; }
        public string IdCode { get; set; }
        public int IdType { get; set; }
    }

    public class UnblockerOutputRequestTest
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        public static UnblockerOutputRequestTest Set(UnblockerInputRequestTest unBlockerInput)
        {
            if (unBlockerInput == null) return null;

            return new UnblockerOutputRequestTest
            {
                ShahabId = unBlockerInput.ShahabId,
                IdCode = unBlockerInput.IdCode,
                IdType = unBlockerInput.IdType,
            };
        }
    }
}

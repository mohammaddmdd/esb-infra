
using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Chakad.ChallengeCode.Models.SubTestModels
{
    public class CustomerTestInput
    {        
        public string ShahabId { get; set; }
        
        public string IdCode { get; set; }
        
        public int IdType { get; set; }
    }

    public class CustomerTestOutput
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]

        public int IdType { get; set; }

        internal static CustomerTestOutput Set(CustomerTestInput customer)
        {
            if (customer == null) return null;

            return new CustomerTestOutput
            {
                ShahabId = customer.ShahabId,
                IdCode = customer.IdCode,
                IdType = customer.IdType
            };
        }
    }
}

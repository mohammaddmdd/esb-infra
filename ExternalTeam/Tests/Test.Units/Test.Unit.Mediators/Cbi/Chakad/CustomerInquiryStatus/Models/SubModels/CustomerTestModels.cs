
using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerInquiryStatus.Models.SubModels
{
    public class CustomerInputRequestTest
    {        
        public string ShahabId { get; set; }        
        public string IdCode { get; set; }        
        public int IdType { get; set; }
    }

    public class CustomerOutputRequestTest
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }
        internal static CustomerOutputRequestTest Set(CustomerInputRequestTest input)
        {
            if (input == null) return null;

            return new CustomerOutputRequestTest
            {
                ShahabId = input.ShahabId,
                IdCode = input.IdCode,
                IdType = input.IdType
            };
        }
    }
}

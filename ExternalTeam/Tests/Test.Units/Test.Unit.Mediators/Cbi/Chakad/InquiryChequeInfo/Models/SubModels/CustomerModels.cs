using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Models.SubModels
{
    public class CustomerResponseTest
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int? IdType { get; set; }
    }

    public class CustomerResultTest
    {
        public string Name { get; set; }

        public string ShahabId { get; set; }

        public string IdCode { get; set; }

        public int? IdType { get; set; }

        public static CustomerResultTest Set(CustomerResponseTest customerResponse)
        {
            if (customerResponse == null) return null;

            return new CustomerResultTest
            {
                Name = customerResponse.Name,
                IdCode = customerResponse.IdCode,
                IdType = customerResponse.IdType,
                ShahabId = customerResponse.ShahabId
            };
        }
    }
}

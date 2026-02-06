using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Chakad.Deactivation.Models.SubModels
{
    public partial class CustomerInputRequestTest
    {
        [JsonProperty("ShahabId", Required = Required.Always)]
        public string ShahabId { get; set; }

        [JsonProperty("IdCode", Required = Required.Always)]
        public string IdCode { get; set; }

        [JsonProperty("IdType", Required = Required.Always)]
        public int IdType { get; set; }
    }

    public partial class CustomerOutputRequestTest
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        public static CustomerOutputRequestTest Set(CustomerInputRequestTest customerInputRequest)
        {
            if(customerInputRequest == null) return null;

            return new CustomerOutputRequestTest
            {
                ShahabId = customerInputRequest.ShahabId,
                IdCode = customerInputRequest.IdCode,
                IdType = customerInputRequest.IdType,
            };
        }
    }
}

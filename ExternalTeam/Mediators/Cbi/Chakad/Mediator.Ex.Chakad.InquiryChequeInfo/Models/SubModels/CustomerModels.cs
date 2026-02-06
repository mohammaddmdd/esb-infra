using Newtonsoft.Json;

namespace Mediator.Ex.Chakad.InquiryChequeInfo.Models.SubModels
{
    public class CustomerResponse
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

    public class CustomerResult
    {        
        public string Name { get; set; }
     
        public string ShahabId { get; set; }

        public string IdCode { get; set; }

        public int? IdType { get; set; }

        public static CustomerResult Set(CustomerResponse customerResponse)
        {
            if(customerResponse == null) return null;

            return new CustomerResult
            {
                Name = customerResponse.Name,
                IdCode = customerResponse.IdCode,
                IdType = customerResponse.IdType,
                ShahabId = customerResponse.ShahabId
            };
        }
    }
}

using Newtonsoft.Json;

namespace Mediator.Ex.Chakad.NonPaymentWarrantInquiry.Models.SubModels
{
    public class CustomerResponse
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public string IdType { get; set; }

        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }
    }

    public class CustomerResult
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public string IdType { get; set; }

        public string ShahabId { get; set; }

        public static CustomerResult Create(CustomerResponse customer)
        {
            if (customer is null)
                return null;
            return new CustomerResult
            {
                Name = customer.Name,
                IdCode = customer.IdCode,
                IdType = customer.IdType,
                ShahabId = customer.ShahabId,
            };
        }
    }
}


using Mediator.Dgt.Pod.Podium.SetOrder.Models.InputRequestModels;
using Newtonsoft.Json;
namespace Mediator.Dgt.Pod.Podium.SetOrder.Models.OutputRequstModels
{
    public class OutputRequestReceiverContact
    {
        [JsonProperty("postal_code")]
        public string PostalCode { get; set; }

        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }

        [JsonProperty("phone_number")]
        public string PhoneNumber { get; set; }

        [JsonProperty("national_code")]
        public string NationalCode { get; set; }

        internal static OutputRequestReceiverContact Create(InputReceiverContact data)
        {
            if (data == null)
                return null;

            return new OutputRequestReceiverContact
            {
                PostalCode = data.PostalCode,
                City = data.City,
                Address = data.Address,
                PhoneNumber = data.PhoneNumber,
                NationalCode = data.NationalCode,
            };
        }
    }
}

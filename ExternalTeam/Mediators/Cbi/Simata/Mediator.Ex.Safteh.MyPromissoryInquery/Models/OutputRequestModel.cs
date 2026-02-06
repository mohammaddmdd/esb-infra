using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.MyPromissoryInquery.Models
{
    public class OutputRequest
    {
        [JsonProperty("nationalNumber")]
        public string NationalNumber { get; set; }

        public static OutputRequest Set(InputRequest request)
        {
            if (request == null)
                return null;

            return new OutputRequest()
            {
                NationalNumber = request.NationalNumber
            };
        }
    }
}

using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.PublishRequestCancel.Models
{
    public class OutputRequest
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("nationalNumber")]
        public string NationalNumber { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                RequestId = inputRequest.RequestId,
                NationalNumber = inputRequest.NationalNumber
            };
        }
    }
}

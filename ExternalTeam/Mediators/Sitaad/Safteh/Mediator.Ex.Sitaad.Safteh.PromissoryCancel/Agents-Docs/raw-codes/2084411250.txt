using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryCancel.Models
{
    public class OutputRequest
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        public static OutputRequest Create(InputRequest input)
        {
            if (input == null) return null;
            return new OutputRequest
            {
                RequestId = input.RequestId
            };
        }
    }
}

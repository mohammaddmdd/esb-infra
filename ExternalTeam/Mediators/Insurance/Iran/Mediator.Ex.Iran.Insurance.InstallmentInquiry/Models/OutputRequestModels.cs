using Newtonsoft.Json;

namespace Mediator.Ex.Iran.Insurance.InstallmentInquiry.Models
{
    public class OutputRequest
    {
        [JsonProperty("controlCode")]
        public string ControlCode { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                ControlCode = inputRequest.ControlCode
            };
        }
    }
}

using Newtonsoft.Json;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models
{
    internal class OutputRequest
    {
        [JsonProperty("code")]
        public int Code { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                Code = inputRequest.Code
            };
        }
    }
}

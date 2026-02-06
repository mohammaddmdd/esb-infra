using Newtonsoft.Json;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models
{
    public class InputRequest
    {
        /// <summary>
        /// کد گروه پرونده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int Code { get; set; }
    }
}

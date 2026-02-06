using Newtonsoft.Json;

namespace Mediator.Cms.InquiryMaknaCustomer.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string CustomerNumber { get; set; }

        public string NationalId { get; set; }


        [JsonProperty(Required = Required.Always)]
        public int ViewDetailType { get; set; }
    }
}

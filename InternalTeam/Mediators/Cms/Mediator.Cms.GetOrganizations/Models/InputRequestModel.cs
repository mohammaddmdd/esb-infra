using Newtonsoft.Json;

namespace Mediator.Cms.GetOrganizations
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string OrganizationName { get; set; }

        public string CustomerNumber { get; set; }

        public int? OrganizationCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int FirstResult { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int MaxResult { get; set; }
    }
}

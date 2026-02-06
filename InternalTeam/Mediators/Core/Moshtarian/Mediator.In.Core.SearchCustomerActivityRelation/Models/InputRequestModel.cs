using Newtonsoft.Json;

namespace Mediator.In.Core.SearchCustomerActivityRelation.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        public List<string> CustomerNumbers { get; set; }
    }
}

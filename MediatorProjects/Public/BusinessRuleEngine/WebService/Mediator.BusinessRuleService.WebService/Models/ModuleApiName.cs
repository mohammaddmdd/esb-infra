using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.BusinessRule.WebService
{
    public class ModuleApiName
    {
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string ModuleName { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string ApiName { get; set; }

    }


}

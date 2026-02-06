using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.SSO.GetPersonnelInfoWithSsoId.Input.Models.GetPersonnelInfoWithSsoIdModels
{
    public class GetPersonnelInfoWithSsoIdInput
    {
        /// <summary>
        /// شناسه sso
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SsoId { get; set; }
    }
}
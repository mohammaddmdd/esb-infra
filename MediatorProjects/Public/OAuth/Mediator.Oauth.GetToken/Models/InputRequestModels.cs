using Mediator.OAuth.GetToken.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.OAuth.GetToken.Models;

public class InputRequest
{
    [JsonProperty(Required =Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
    public string ClientId { get; set; }

    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
    public string ClientSecret { get; set; }

    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
    public string GrantType { get; set; }

    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
    public string Scope { get; set; }

    public ClientClaim? ClientClaims { get; set; }

    public static InputRequest Create(string clientId,string clientSecret,string scope,string grantType, ClientClaim? clientClaim)
    {
        return new InputRequest()
        {
            ClientId = clientId,
            ClientSecret = clientSecret,
            Scope = scope,
            GrantType = grantType,
            ClientClaims = clientClaim
        };
    }
}

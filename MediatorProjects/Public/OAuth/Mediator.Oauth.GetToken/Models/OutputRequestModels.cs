using Mediator.OAuth.GetToken.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.OAuth.GetToken.Models;

public class OutputRequest
{
    public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest, ClientClaimsForSend clientClaims)
    {
        if (inputRequest is null) return null;

        return new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("grant_type", inputRequest.GrantType),
                new KeyValuePair<string, string>("client_id", inputRequest.ClientId),
                new KeyValuePair<string, string>("client_secret", inputRequest.ClientSecret),
                new KeyValuePair<string, string>("scope", inputRequest.Scope),
                new KeyValuePair<string, string>("client_claims", clientClaims.ToSafeJson()),
            };
    }
}

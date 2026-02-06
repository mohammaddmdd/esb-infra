
using Newtonsoft.Json;

namespace Mediator.OAuth.GetToken.Models.SubModels;

public class ClientClaimsForSend
{
    [JsonProperty("branch_code")]
    public string BranchCode { get; set; }

    [JsonProperty("server_address")]
    public string ServerAddress { get; set; }

    [JsonProperty("session_id")]
    public string SessionId { get; set; }

    public static ClientClaimsForSend Create(InputRequest inputRequestModel)
    {
        return new ClientClaimsForSend()
        {
            BranchCode = inputRequestModel?.ClientClaims?.BranchCode,
            ServerAddress = inputRequestModel?.ClientClaims?.ServerAddress,
            SessionId = inputRequestModel?.ClientClaims?.SessionId
        };
    }
}

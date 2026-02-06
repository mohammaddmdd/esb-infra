using Newtonsoft.Json;

namespace Mediator.OAuth.GetToken.Models.SubModels;

public class ResultData
{
    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public string AccessToken { get; set; }

    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public string TokenType { get; set; }

    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public int? ExpiresIn { get; set; }

    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public string Scope { get; set; }

    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public int? Iat { get; set; }

    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public string Error { get; set; }

    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public string ErrorDescription { get; set; }

    public static ResultData Create(Response response)
    {
        return new ResultData()
        {
            AccessToken = !string.IsNullOrWhiteSpace(response?.AccessToken) ? response.AccessToken : null,
            Error = !string.IsNullOrWhiteSpace(response?.Error) ? response.Error : null,
            ErrorDescription = !string.IsNullOrWhiteSpace(response?.ErrorDescription) ? response.ErrorDescription : null,
            ExpiresIn = response?.ExpiresIn,
            Iat = response?.Iat,
            Scope = !string.IsNullOrWhiteSpace(response?.Scope) ? response.Scope : null,
            TokenType = !string.IsNullOrWhiteSpace(response?.TokenType) ? response.TokenType : null,
        };
    }
}

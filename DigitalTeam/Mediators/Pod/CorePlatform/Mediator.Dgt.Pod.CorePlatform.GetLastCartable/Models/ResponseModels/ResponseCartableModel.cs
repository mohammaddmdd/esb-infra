

using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.GetLastCartable.Models.ResponseModels;

public class ResponseCartable
{
    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("issuer")]
    public ResponseUser Issuer { get; set; }

    [JsonProperty("confirmers")]
    public List<ResponseRequester> Confirmers { get; set; }

    [JsonProperty("requesters")]
    public List<ResponseRequester> Requesters { get; set; }

    [JsonProperty("ruleExpression")]
    public string RuleExpression { get; set; }

    [JsonProperty("confirmToolCode")]
    public List<string> ConfirmToolCode { get; set; }

    [JsonProperty("creationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("number")]
    public long? Number { get; set; }

    [JsonProperty("lastVersion")]
    public bool? LastVersion { get; set; }

    [JsonProperty("description")]
    public string Description { get; set; }

    [JsonProperty("requestStatus")]
    public string RequestStatus { get; set; }

}

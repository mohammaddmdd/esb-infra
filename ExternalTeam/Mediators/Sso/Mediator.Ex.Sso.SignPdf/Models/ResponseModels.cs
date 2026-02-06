using Mediator.Ex.Sso.SignPdf.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sso.SignPdf.Models;

public class Response
{
    [JsonProperty("rs_code")]
    public int RsCode { get; set; }

    [JsonProperty("signed_data")]
    public string SignedData { get; set; }

    [JsonProperty("error_message")]
    public ErrorMessage ErrorMessage { get; set; }
}   

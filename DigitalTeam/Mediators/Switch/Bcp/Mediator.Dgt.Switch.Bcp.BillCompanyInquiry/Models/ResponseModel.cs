using Newtonsoft.Json;

namespace Mediator.Dgt.Switch.Bcp.BillCompanyInquiry.Models;

public class Response
{
    [JsonProperty("RsCode")]
    public int? RsCode { get; set; }

    [JsonProperty("LASTPAGE")]
    public string LastPage { get; set; }

    [JsonProperty("PAGE")]
    public string Page { get; set; }

    [JsonProperty("bills")]
    public string Bills { get; set; }

    [JsonProperty("LINENUMBER")]
    public string LineNumber { get; set; }

    [JsonProperty("TOTALCOUNT")]
    public string TotalCount { get; set; }

    [JsonProperty("Error")]
    public string Error { get; set; }
}
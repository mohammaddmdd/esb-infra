using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Models.ResponseModels;

public class ResponseInvoice
{
    [JsonProperty("error")]
    public bool? Error { get; set; }

    [JsonProperty("message")]
    public string Message { get; set; }

    [JsonProperty("invoiceID")]
    public string InvoiceId { get; set; }

    [JsonProperty("invoiceAmount")]
    public decimal? InvoiceAmount { get; set; }

    [JsonProperty("date")]
    public DateTime? Date { get; set; }
}
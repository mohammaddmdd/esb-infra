using Newtonsoft.Json;

namespace Mediator.Dgt.Switch.Bcp.BillCompanyInquiry.Models.ResponseModels;

public class ResponseBill
{
    [JsonProperty("BILL_ID")]
    public string BillId { get; set; }

    [JsonProperty("Company_Name")]
    public string CompanyName { get; set; }

    [JsonProperty("Company_Name_EN")]
    public string CompanyNameEnglish { get; set; }

    [JsonProperty("Organization_Type")]
    public long? OrganizationType { get; set; }

    [JsonProperty("Company_Code")]
    public long? CompanyCode { get; set; }

    [JsonProperty("Transaction_date")]
    public string TransactionDate { get; set; }

    [JsonProperty("Transaction_time")]
    public string TransactionTime { get; set; }

    [JsonProperty("Terminal_Code")]
    public string TerminalCode { get; set; }

    [JsonProperty("Terminal_type")]
    public long? TerminalType { get; set; }

    [JsonProperty("Transaction_sender")]
    public string TransactionSender { get; set; }

    [JsonProperty("Pan")]
    public string Pan { get; set; }

    [JsonProperty("Transaction_State")]
    public string TransactionState { get; set; }

    [JsonProperty("Rs_code")]
    public long? RsCode { get; set; }

    [JsonProperty("ERROR")]
    public string Error { get; set; }

    [JsonProperty("reverse_state")]
    public string ReverseState { get; set; }

    [JsonProperty("Settle_date")]
    public string SettleDate { get; set; }

    [JsonProperty("Payment_id")]
    public string PaymentId { get; set; }

    [JsonProperty("Amount")]
    public decimal? Amount { get; set; }

    [JsonProperty("File_Number")]
    public string FileNumber { get; set; }

    [JsonProperty("Period")]
    public string Period { get; set; }

    [JsonProperty("SERVICE_TYPE_CODE")]
    public string ServiceTypeCode { get; set; }
}
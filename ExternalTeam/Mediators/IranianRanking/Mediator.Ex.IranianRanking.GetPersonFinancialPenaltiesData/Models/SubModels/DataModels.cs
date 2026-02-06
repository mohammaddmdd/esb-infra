
using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetPersonFinancialPenaltiesData.Models.SubModels;

public class DataResponse
{
    [JsonProperty("nationalCode")]
    public string NationalCode { get; set; }

    [JsonProperty("accountingDate")]
    public string AccountingDate { get; set; }

    [JsonProperty("insolvencyCount")]
    public long? InsolvencyCount { get; set; }

    [JsonProperty("bunkruptcyCount")]
    public long? BunkruptcyCount { get; set; }

    [JsonProperty("insolvencySumPenalty")]
    public long? InsolvencySumPenalty { get; set; }

    [JsonProperty("sumExecuteSumPenaltyAmount")]
    public long? SumExecuteSumPenaltyAmount { get; set; }

    [JsonProperty("sumNotExecuteCount")]
    public long? SumNotExecuteCount { get; set; }

    [JsonProperty("sumNotExecuteSumPenaltyAmount")]
    public long? SumNotExecuteSumPenaltyAmount { get; set; }

    [JsonProperty("sumExecuteCount")]
    public long? SumExecuteCount { get; set; }

    [JsonProperty("errorCode")]
    public string ErrorCode { get; set; }

    [JsonProperty("errorDescription")]
    public string ErrorDescription { get; set; }
}

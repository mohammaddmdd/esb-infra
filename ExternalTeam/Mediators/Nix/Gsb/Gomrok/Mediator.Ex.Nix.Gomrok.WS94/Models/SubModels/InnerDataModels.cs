using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Gomrok.WS94.Models.SubModels;

public class InnerData
{
    /// <summary>
    /// پاسخ استعلام
    /// </summary>
    [JsonProperty("result")]
    public bool? Result { get; set; }

    /// <summary>
    /// توضیحات
    /// </summary>
    [JsonProperty("description")]
    public string Description { get; set; }

    /// <summary>
    ///  شماره حساب ذینفع ضمانت نامه
    /// </summary>
    [JsonProperty("payeeAccountNumber")]
    public string PayeeAccountNumber { get; set; }

    
    [JsonProperty("financialCode")]
    public string FinancialCode { get; set; }
}

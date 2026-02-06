using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Gomrok.WS99.Models.SubModels;

public class InnerData
{
    /// <summary>
    /// پاسخ استعلام
    /// </summary>
    [JsonProperty("inquiryResponse")]
    public bool? InquiryResponse { get; set; }

    /// <summary>
    /// توضیحات
    /// </summary>
    [JsonProperty("description")]
    public string Description { get; set; }

    /// <summary>
    ///  موارد پرداخت ضمانتنامه 
    /// </summary>
    [JsonProperty("bankGuaranteeNo")]
    public string BankGuaranteeNo { get; set; }
}

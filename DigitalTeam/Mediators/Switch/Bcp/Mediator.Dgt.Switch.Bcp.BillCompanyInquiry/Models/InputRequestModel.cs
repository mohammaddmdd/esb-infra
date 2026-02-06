using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Switch.Bcp.BillCompanyInquiry.Models;

public class InputRequest
{
    // <summary>
    /// شناسه قبض
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    public long BillId { get; set; }

    // <summary>
    /// شناسه پرداخت
    /// </summary>
    public long? PaymentId { get; set; }

    // <summary>
    /// تاریخ از
    /// </summary>
    [JsonConverter(typeof(ESBJsonConverter), "pdatetime(yyyy/MM/dd)=>1194;")]
    public string FromDate { get; set; }

    // <summary>
    /// تاریخ تا
    /// </summary>
    [JsonConverter(typeof(ESBJsonConverter), "pdatetime(yyyy/MM/dd)=>1194;")]
    public string ToDate { get; set; }

    /// <summary>
    ///شماره صفحه
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    public long PageNumber { get; set; }

    /// <summary>
    ///تعداد در صفحه
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    public long PageSize { get; set; }

}

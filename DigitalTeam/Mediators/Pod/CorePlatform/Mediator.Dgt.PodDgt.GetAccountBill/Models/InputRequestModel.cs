using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.PodDgt.GetAccountBill.Models;

public class InputRequest
{
    /// <summary>
    /// اندازه لیست خروجی
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "Range(1::)=>1194")]
    public long Size { get; set; }

    /// <summary>
    /// فاصله از مبدا لیست خروجی
    /// </summary>
    public long? Offset { get; set; }

    /// <summary>
    /// حد پایین تاریخ صورت حساب
    /// </summary>
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)=>1194")]
    public string FromDate { get; set; }

    /// <summary>
    /// حد بالای تاریخ صورت حساب
    /// </summary>
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)=>1194")]
    public string ToDate { get; set; }

    /// <summary>
    /// جست و جوی در شرح صورت حساب
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// حد پایی مبلغ صورت حساب
    /// </summary>
    public decimal? FromAmount { get; set; }

    /// <summary>
    /// حد بالای مبلغ صورت حساب
    /// </summary>
    public decimal? ToAmount { get; set; }

    /// <summary>
    /// کد صنف مبدا کسب و کار
    /// </summary>
    public int? GuildCode { get; set; }

    /// <summary>
    /// حساب های مسدودی یا غیر مسدودی
    /// </summary>
    public bool? Block { get; set; }

    /// <summary>
    ///  فیلتر بر اساس کد ارز
    /// </summary>
    public string Currencies { get; set; }

    /// <summary>
    /// بدهکار / بستانکار
    /// </summary>
    public bool? Debtor { get; set; }

    /// <summary>
    ///  صورتحساب قابل برداشت
    /// </summary>
    public bool? WithdrawableAccount { get; set; }

    /// <summary>
    /// کد کیف پول
    /// </summary>
    public string Wallet { get; set; }

    /// <summary>
    /// شماره سند
    /// </summary>
    public long? DocumentId { get; set; }

    /// <summary>
    /// نوع علت سند
    /// </summary>
    public string EntityType { get; set; }

    /// <summary>
    /// شناسه موجودیت علت سند
    /// </summary>
    public long? EntityId { get; set; }

    /// <summary>
    /// شماره حساب
    /// </summary>
    public string DepositNumber { get; set; }
}
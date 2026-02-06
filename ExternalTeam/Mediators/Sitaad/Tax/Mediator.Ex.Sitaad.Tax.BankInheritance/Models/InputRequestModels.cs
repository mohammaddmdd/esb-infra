using Mediator.Ex.Sitaad.Tax.BankInheritance.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Tax.BankInheritance.Models;

public class InputRequest
{
    /// <summary>
    /// شناسه یکتای اطلاعات ارسالی
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
    public string SourceId { get; set; }

    /// <summary>
    /// نام متوفی
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
    public string Name { get; set; }

    /// <summary>
    /// نام خانوادگی متوفی
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
    public string Family { get; set; }

    /// <summary>
    /// کد ملی/ شناسه اتباع
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
    public string NationalId { get; set; }

    /// <summary>
    /// کد ملی/ شناسه اتباع
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    public int PersonType { get; set; }

    /// <summary>
    /// نام استان محل سکونت متوفی
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
    public string StateName { get; set; }

    /// <summary>
    /// کد استان محل سکونت متوفی
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
    public string StateCode { get; set; }

    /// <summary>
    /// نام شهر محل سکونت متوفی
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
    public string CityName { get; set; }

    /// <summary>
    /// کد شهر محل سکونت متوفی
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
    public string CityCode { get; set; }

    /// <summary>
    /// کد پستی محل سکونت متوفی
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
    public string PostCode { get; set; }

    /// <summary>
    /// تاریخ تولد متوفی
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyyMMdd)=>1207")]
    public string BirthDate { get; set; }

    /// <summary>
    /// تاریخ وفات متوفی
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyyMMdd)=>1207")]
    public string DeathDate { get; set; }

    /// <summary>
    /// شماره گواهی انحصار وراثت
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
    public string CertificateNumber { get; set; }

    /// <summary>
    /// وضعیت گواهی شهادت متوفی
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    public int MartyrCertificationStatus { get; set; }

    /// <summary>
    /// جزئیات اطلاعات انحصار وراثت
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    public List<InheritanceInfoInputRequest> InheritanceInfos { get; set; }
}

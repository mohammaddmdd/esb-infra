using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Ex.Sitaad.SabteAhval.MarriageInquiry.Models;

public class InputRequest
{
    [Description("شماره ملی زوج")]
    [JsonProperty(Required = Required.Always)]
    public long ManNin { get; set; }

    [Description("تاریخ تولد زوج")]
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
    public string ManDateOfBirthSun { get; set; }

    [Description("شماره ملی زوجه")]
    [JsonProperty(Required = Required.Always)]
    public long WomanNin { get; set; }

    [Description("تاریخ تولد زوجه")]
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
    public string WomanDateOfBirthSun { get; set; }

    [Description("تاریخ ازدواج")]
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
    public string RelationDate { get; set; }
    
}

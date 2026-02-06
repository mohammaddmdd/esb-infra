using Newtonsoft.Json;
using Newtonsoft.Json;
using System.ComponentModel;
using System.Collections.Generic;
using Mediator.Ex.PodIpg.SendOtp.Shared;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;

namespace Mediator.Ex.PodIpg.SendOtp.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string KeyId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CellphoneNumber { get; set; }

        [Description("نوع شناسه")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string IdentityType { get; set; }

        [Description("نوع پاسخ")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;WhiteList(code,token)=>1194")]
        public string ResponseType { get; set; }

        [Description("محدوده")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Scope { get; set; }

        [Description("کدملی")]
        public string Nationalcode { get; set; }

        [Description("شناسه کلاینت")]
        public string ClientId { get; set; }

        public string Referrer { get; set; }

        public string ReferrerType { get; set; }

        [Description("شماره سریال کارت ملی")]
        public string NationalCodeSerial { get; set; }

        [Description("تاریخ تولد")]
        public string BirthDate { get; set; }

        [Description("اجازه لاگین در پاد")]
        public string LoginAsUserId { get; set; }

        public string LoginAsRelativeNationalCode { get; set; }

        public string LoginAsUserNameChild { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Range(4::)=>1194")]
        public int? CodeLength { get; set; }

        public string State { get; set; }

        public string CodeChallenge { get; set; }

        public string CodeChallengeMethod { get; set; }        
    }
}

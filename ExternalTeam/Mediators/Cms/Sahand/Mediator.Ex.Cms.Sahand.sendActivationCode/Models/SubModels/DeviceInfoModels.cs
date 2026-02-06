using Mediator.Ex.Cms.Sahand.SendActivationCode.Helpers;
using Mediator.Ex.Cms.Sahand.SendActivationCode.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.ComponentModel;
using System.Linq;
using System.Text.RegularExpressions;

namespace Mediator.Ex.Cms.Sahand.SendActivationCode.Models.SubModels
{
    public class DeviceInfoInputRequest
    {
        [Description("نام دستگاه")]
        [JsonProperty("deviceName", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:64)=>1114")]
        public string DeviceName { get; set; }


        [Description("شماره سریال دستگاه")]
        [JsonProperty("serialNumber", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:64)=>1114")]
        public string SerialNumber { get; set; }


        [Description("نوع دستگاه")]
        [JsonProperty("formFactor", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:64)=>1114")]
        public string FormFactor { get; set; }


        [Description("نام سیستم عامل دستگاه")]
        [JsonProperty("osName", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:32)=>1114")]
        public string OsName { get; set; }


        [Description("نسخه سیستم عامل دستگاه")]
        [JsonProperty("osVersion", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:32)=>1114")]
        public string OsVersion { get; set; }


        internal void Validate()
        {
            if (!CommonHelper.IsStringInUpper(FormFactor))
                throw new MediatorException("Invalid information format", (int)RsCodeType.InvalidFormat, ExceptionHelper.GenerateErrors((int)RsCodeType.InvalidFormat, nameof(FormFactor), FormFactor));

            if (!CommonHelper.IsStringInUpper(OsName))
                throw new MediatorException("Invalid information format", (int)RsCodeType.InvalidFormat, ExceptionHelper.GenerateErrors((int)RsCodeType.InvalidFormat, nameof(OsName), OsName));

            if (!IsValidVersion(OsVersion))
                throw new MediatorException("Invalid information format", (int)RsCodeType.InvalidFormat, ExceptionHelper.GenerateErrors((int)RsCodeType.InvalidFormat, nameof(OsVersion), OsVersion));

        }
        private static bool IsValidVersion(string str)
        {
            return Regex.IsMatch(str, @"^\d") && Regex.IsMatch(str, @"(\d+)$") && str.All(c => Char.IsDigit(c) || c == '.');
        }
    }
}

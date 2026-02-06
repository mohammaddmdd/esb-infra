using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.PodIpg.HandShake.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شناسه دستگاه کاربر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DeviceUid { get; set; }

        /// <summary>
        /// نام دستگاه کاربر
        /// </summary>
        public string DeviceName { get; set; }

        /// <summary>
        /// سیستم عامل دستگاه
        /// </summary>
        public string DeviceOs { get; set; }

        /// <summary>
        /// نسخه نرم افزار دستگاه
        /// </summary>
        public string DeviceAppVersion { get; set; }

        /// <summary>
        /// نسخه سیستم عامل دستگاه
        /// </summary>
        public string DeviceOsVersion { get; set; }

        /// <summary>
        /// نوع دستگاه
        /// </summary>
        public string DeviceType { get; set; }

        public string DeviceLat { get; set; }

        public string DeviceLon { get; set; }

        public string DeviceAppName { get; set; }

        public string DeviceClientIp { get; set; }

        /// <summary>
        /// الگوریتم کلید
        /// </summary>
        public string Algorithm { get; set; }

        /// <summary>
        /// شناسه مشتری
        /// </summary>
        public string ClientId { get; set; }

    }
}
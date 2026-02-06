using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.IssuableChequeIssuance.Models.InputRequestModel
{
    internal class InputAcquireInfo
    {
        /// <summary>
        /// نوع مشتری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool RealCustomer { get; set; }

        /// <summary>
        /// کد ایزو کشور
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string NationalityCode { get; set; }

        /// <summary>
        /// نام  /نام شرکت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string FirstName { get; set; }

        /// <summary>
        /// نام خانوادگی
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// کد شناسایی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string NationalCode { get; set; }

        /// <summary>
        /// کد شهاب
        /// </summary>
        public string ShahabCode { get; set; }
    }
}

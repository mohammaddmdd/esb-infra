using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Core.Guarantee.ChangeStakeholder.Models
{
    public class InputRequest
    {
        /// <summary>
        /// سپرده دریافت وجه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string GuaranteeFileCode { get; set; }

        /// <summary>
        /// شماره مشتری متقاضی
        /// </summary>
        public string CustomerNumber { get; set; }

        /// <summary>
        /// نوع متقاضی
        /// </summary>
        public bool? IsReal { get; set; }

        /// <summary>
        /// نام متقاضی
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// نام خانوادگی متقاضی
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// کد/شناسه ملی/کد فراگیر متقاضی
        /// </summary>
        public string NationalCode { get; set; }

        /// <summary>
        /// شماره شناسنامه/شماره ثبت متقاضی
        /// </summary>
        public string CertificationNumber { get; set; }

        /// <summary>
        /// آدرس متقاضی
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// کد پستی متقاضی
        /// </summary>
        public string PostalCode { get; set; }

        /// <summary>
        /// شماره تلفن همراه متقاضی
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// نوع تابعیت متقاضی
        /// </summary>
        public bool? IsForeign { get; set; }

        /// <summary>
        /// دولتی/غیر دولتی بودن متقاضی
        /// </summary>
        public bool? IsStateOwned { get; set; }

        /// <summary>
        /// سایز متقاضی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PractitionerTypeCode { get; set; }
    }
}
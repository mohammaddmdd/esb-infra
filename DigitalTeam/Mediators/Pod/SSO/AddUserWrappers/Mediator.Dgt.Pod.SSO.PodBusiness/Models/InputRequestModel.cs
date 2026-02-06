using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Dgt.Pod.SSO.PodBusiness.Models
{
    public class InputRequest
    {
        [Description("نام کاربری")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PreferredUsername { get; set; }

        [Description("نام کاربر جدید")]
        public string GivenName { get; set; }

        [Description("نام خانوادگی کاربر")]
        public string FamilyName { get; set; }

        [Description("ایمیل کاربر")]
        public string Email { get; set; }

        [Description("شماره تلفن کاربر")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PhoneNumber { get; set; }

        [Description("ارجاع دهنده و معرف")]
        public string Referrer { get; set; }

        [Description("نوع ارجاع دهنده یا معرف	")]
        public string ReferrerType { get; set; }

        [Description("اطلاعات مربوط به metadata کلاینت")]
        public string ClientMetadata { get; set; }

        public string UserMetadata { get; set; }

        [Description("اجازه تایید")]
        public string Verify { get; set; }

        public string CreatorIdentity { get; set; }

        public string CreatorType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string NationalCode { get; set; }

        #region EditUserInputRequest

        public string IdentityType { get; set; }

        #endregion
    }
}
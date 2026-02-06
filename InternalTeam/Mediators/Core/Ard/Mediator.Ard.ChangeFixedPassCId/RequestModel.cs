using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Ard.ChangeFixedPassCId
{
    public class RequestModel
    {
        [Description("شماره مشتری")]
        [JsonProperty(Required = Required.Always, PropertyName = "customerNumber")]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string CustomerNumber { get; set; }

        [Description("رمز قدیم")]
        [JsonProperty(Required = Required.Always, PropertyName = "oldPassword")]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string OldPassword { get; set; }

        [Description("رمز جدید")]
        [JsonProperty(Required = Required.Always, PropertyName = "newPassword")]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string NewPassword { get; set; }

        [Description("تائید رمز جدید")]
        [JsonProperty(Required = Required.Always, PropertyName = "newPasswordConfirmation")]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string NewPasswordConfirmation { get; set; }
    }
}

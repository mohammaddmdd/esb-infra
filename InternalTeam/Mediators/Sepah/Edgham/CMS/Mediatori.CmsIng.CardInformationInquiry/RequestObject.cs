using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.CmsIng.CardInformationInquiry
{
    public class RequestObject
    {
        [Description("شماره کارت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string CardPan { get; set; }
    }
}

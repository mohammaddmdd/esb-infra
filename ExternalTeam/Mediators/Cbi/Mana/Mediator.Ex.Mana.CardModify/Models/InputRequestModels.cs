using System.Linq;
using Newtonsoft.Json;
using System.ComponentModel;
using System.Collections.Generic;
using Mediator.Ex.Mana.CardModify.Shares.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Mana.CardModify.Models
{
    public class InputRequest
    {
        [Description("کد پیگیری ارسالی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(:8)=>1114")]
        public string Trace { get; set; }

        [Description("نام دارنده کارت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:80)=>1114")]
        public string FirstName { get; set; }

        [Description("نام خانوادگی دارنده کارت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:100)=>1114")]
        public string LastName { get; set; }

        [Description("نوع شخص")]
        [JsonProperty(Required = Required.Always)]       
        public int PersonType { get; set; }

        [Description("کد ملی/شناسه ملی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(:15)=>1114")]
        public string Code { get; set; }

        [Description("شماره کارت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string Pan { get; set; }

        [Description("شماره همراه دارنده کارت")]
       // [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194")]
        public string MobileNumber { get; set; }

        [Description("شماره شباء حساب اصلی متصل به کارت")]
       // [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(26:26)=>1114")]
        public string Iban { get; set; }

        [Description("شماره حسابهای متصل به کارت")]
       // [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:500)=>1114")]
        public string Accounts { get; set; }

        [Description("وضعیت کارت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:300)=>1114")]
        public string State { get; set; }


        internal void Validate()
        {
            var errorList = new List<ErrorItemWithValue>();

            if (Pan.Length != 16 && Pan.Length != 19)
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.InvalidCardLength, ParamName = nameof(Pan), ParamPath = nameof(Pan), Values = new List<object> { Pan } });

            if (errorList.Any())
                throw new MediatorException("invalid Input", (int)RsCodeType.WrongInputParameters, errorList);
        }
    }
}

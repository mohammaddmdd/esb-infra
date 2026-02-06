using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Mediator.Ex.Mana.CardEnrollment.Models
{
    public class InputRequest
    {
        [Description("کد پیگیری ارسالی")]
        [JsonProperty(Required =Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:8)=>1114;NumericString=>1194")]
        public string Trace { get; set; }

        [Description("شماره کارت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194;NonEmptyString=>3064")]
        public string Pan { get; set; }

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

        [Description("کد ملی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:15)=>1114;NumericString=>1194")]
        public string Code { get; set; }

        [Description("شماره همراه دارنده کارت")]
        //[JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194")]
        public string MobileNumber { get; set; }

        [Description("شماره شباء حساب اصلی متصل به کارت")]
        //[JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(26:26)=>1114")]
        public string Iban { get; set; }

        [Description("لیست شماره حسابهای متصل به کارت")]
        //[JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:450)=>1114")]
        public string Accounts { get; set; }

        internal void Validate()
        {
            var errorList = new List<ErrorItemWithValue>();

            if (Pan.Length != 16 && Pan.Length != 19)
                errorList.Add(new ErrorItemWithValue { Code = 3199, ParamName = nameof(Pan), ParamPath = nameof(Pan), Values = new List<object> { Pan } });

            if (errorList.Any())
                throw new MediatorException("invalid Input", 1038, errorList);
        }
    }
}

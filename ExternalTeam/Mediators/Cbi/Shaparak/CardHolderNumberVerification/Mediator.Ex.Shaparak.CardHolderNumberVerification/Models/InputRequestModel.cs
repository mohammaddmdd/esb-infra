using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Ex.Shaparak.CardHolderNumberVerification.Models
{
   public class InputRequest
    {
        [Description("شماره رهگیری درخواست")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(8:64)=>1114")]
        public string TrackingNumber { get; set; }


        [Description("شماره کارت/شاخص کارت مبدأ")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(16:19)=>1114")]
        public string SourcePan { get; set; }


        [Description("شماره تلفن همراه")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(11:11)=>1114")]
        public string CellphoneNumber { get; set; }


        [Description("شماره کارت/شاخص کارت مقصد")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(16:19)=>1114")]
        public string DestinationPan { get; set; }


        [Description("مبلغ تراکنش")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:12)=>1194")]
        public long Amount { get; set; }


        [Description("نوع تراکنش")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int TransactionType { get; set; }


        [Description("شماره پذیرنده")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString => 3064;Length(15:15)=>1114")]
        public string AcceptorCode { get; set; }


        [Description("شماره پایانه")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString => 3064;Length(8:8)=>1114")]
        public string TerminalNumber { get; set; }


        [Description("نوع پایانه")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int TerminalType { get; set; }


        [Description("آدرس فراخوانی پایانه	")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString => 3064;Length(7:15)=>1114")]
        public string AccessAddress { get; set; }


        //[Description("نوع فاکتور امنیتی")]
        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        //public int SecurityType { get; set; }


        [Description("شماره مرجع بازیابی تراکنش")]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:12)=>1114")]
        public string Rrn { get; set; }


        [Description("شماره پیگیری تراکنش")]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:6)=>1194")]
        public int Stan { get; set; }


        //[Description("فاکتور امنیتی")]
        //[JsonConverter(typeof(ESBJsonConverter), "Length(16:512)=>1114")]
        //public string SecurityFactor { get; set; }
    }
}

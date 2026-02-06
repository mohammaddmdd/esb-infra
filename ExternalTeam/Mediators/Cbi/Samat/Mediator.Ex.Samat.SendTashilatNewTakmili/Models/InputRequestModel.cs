
using System.Linq;
using Newtonsoft.Json;
using System.ComponentModel;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Samat.SendTashilatNewTakmili.Shared;

namespace Mediator.Ex.Samat.SendTashilatNewTakmili.Models
{
    public class InputRequest
    {
        [JsonProperty("BankPrcnt")]
        [Description("درصد سهم بانک")]
        public string BankPrcnt { get; set; }

        [JsonProperty("BoodjeBand")]
        [Description("بند بودجه")]
        public string BoodjeBand { get; set; }

        [JsonProperty("BoodjeTbsr")]
        [Description("تبصره بودجه")]
        public string BoodjeTbsr { get; set; }

        [JsonProperty("BoodjeYear")]
        [Description("سال بودجه")]
        public string BoodjeYear { get; set; }

        [JsonProperty("ProgramMade")]
        [Description("ماده برنامه")]
        public string ProgramMade { get; set; }

        [JsonProperty("ProgramNo")]
        [Description("شماره برنامه توسعه")]
        public string ProgramNo { get; set; }

        [JsonProperty("TarhType")]
        [Description("نوع طرح یا پرونده تسهیلاتی")]
        public string TarhType { get; set; }
        
        [Description("کد محل مصرف")]
        public string ConsumeLocCd { get; set; }
       
        [Description("زیر بخش اقتصادی")]
        public string EconomicDtl { get; set; }
        
        [Description("بخش اقتصادی")]
        public string EconomicPrt { get; set; }
        
        [Description("تعداد اقساط تسهیلات")]        
        public string QestCount { get; set; }
        
        [Description("تفکیک تسهیلات")]        
        public string TafkikTas { get; set; }
        
        [Description("منبع تامین تسهیلات / تعهدات")]        
        public string TasResource { get; set; }
        
        [Description("چگونگی استفاده از تسهیلات")]        
        public string UseType { get; set; }
        
        [Description("نوع مالکیت")]
        public string OwnerType { get; set; }
       
        [Description("تعداد شاغلین")]
        public string PersonCount { get; set; }
        
        [Description("هدف از دریافت تسهیلات")]
        public string ReceiveGole { get; set; }
        
        [Description("شماره پیگیری")]
        public string RequestNum { get; set; }
    }
}

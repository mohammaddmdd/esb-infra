using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.PodIpg.LoanPlanList.Models
{
    public class InputRequest
    {
        [Description("شناسه طرح")]
        public string Id { get; set; }

        [Description("نام طرح")]
        public string Name { get; set; }

        [Description("وضعیت طرح")]
        public string Active { get; set; }

        [Description("شروع بازه تاریخ ایجاد طرح")]
        public string CreateDateFrom { get; set; }

        [Description("پایان بازه تاریخ ایجاد طرح")]
        public string CreateDateTo { get; set; }

        [Description("ایجادکننده طرح")]
        public string Creator { get; set; }

        [Description("شناسه تسهیلات دهنده طرف قرارداد طرح")]
        public string GrantorId { get; set; }

        [Description("شناسه قرارداد طرح")]
        public string ContractId { get; set; }

        [Description("نرخ سود")]
        public string InterestRate { get; set; }

        [Description("قابل استفاده بودن طرح")]
        public string Useable { get; set; }

        [Description("کد گروه پرونده کارت اعتباری")]
        public string CardAccountGroupCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int Offset { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int Size { get; set; }
    }
}

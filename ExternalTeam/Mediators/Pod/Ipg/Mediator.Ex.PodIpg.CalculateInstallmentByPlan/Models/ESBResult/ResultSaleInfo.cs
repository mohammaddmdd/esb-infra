using Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Helpers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.ESBResult
{
    public class ResultSaleInfo
    {
        public long? Id { get; set; }
        public decimal? DiscountPercent { get; set; }
        [JsonConverter(typeof(LongToDateConverter))]
        public long? StartDate { get; set; }
        [JsonConverter(typeof(LongToDateConverter))]
        public long? EndDate { get; set; }
        public string Type { get; set; }
    }
}

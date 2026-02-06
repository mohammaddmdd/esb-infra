using Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Helpers;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.ESBResult
{
    public class ResultContract
    {
        public long? Id { get; set; }
        public string Guarantor { get; set; }
        public string Name { get; set; }
        public ResultGrantor Grantor { get; set; }
        public decimal? LoanGrantorCeiling { get; set; }
        [JsonConverter(typeof(LongToDateConverter))]
        public long? CreationDate { get; set; }
        [JsonConverter(typeof(LongToDateConverter))]
        public long? EndDate { get; set; }
        public bool? Active { get; set; }
        public string VersionNumber { get; set; }
        public decimal? CommissionRate { get; set; }
    }
}

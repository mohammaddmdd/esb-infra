using Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Helpers;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.ESBResult
{
    public class ResultPlan
    {
        public long? Id { get; set; }
        public string Name { get; set; }
        public string Script { get; set; }
        public ResultLoanContractSrv Contract { get; set; }
        //public ResultContract Contract { get; set; }
        [JsonConverter(typeof(LongToDateConverter))]
        public long? CreationDate { get; set; }
        public ResultCreator Creator { get; set; }
        public bool? Active { get; set; }
        public decimal? InterestRate { get; set; }
        public string PenaltyScript { get; set; }
        public string CardAccountGroupCode { get; set; }
        public bool? Default { get; set; }
    }
}

using Mediator.Ex.PodIpg.LoanPlanList.Extentions;
using Mediator.Ex.PodIpg.LoanPlanList.Models.ResponseResultModels;

namespace Mediator.Ex.PodIpg.LoanPlanList.Models.ResultModels
{
    public class LoanPlanSrvResult
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string Script { get; set; }

        public LoanContractSrvResult Contract { get; set; }

        //public long? CreationDate { get; set; }
        public string CreationDate { get; set; }

        public UserSrvResult Creator { get; set; }

        public bool? Active { get; set; }

        public decimal? InterestRate { get; set; }

        public string PenaltyScript { get; set; }

        public string CardAccountGroupCode { get; set; }

        public bool? Default { get; set; }

        public long? InstallmentCount { get; set; }

        public long? PeriodCount { get; set; }

        public string PeriodType { get; set; }

        public static LoanPlanSrvResult Set(LoanPlanSrv response)
        {
            if (response == null)
                return null;

            return new LoanPlanSrvResult
            {
                Id = response.Id,
                Name = response.Name,
                Script = response.Script,
                Contract = LoanContractSrvResult.Set(response.Contract),
                CreationDate = response.CreationDate.ToSafeStringDateTimeWithoutDefault(),
                Creator = UserSrvResult.Set(response.Creator),
                Active = response.Active,
                InterestRate = response.InterestRate,
                PenaltyScript = response.PenaltyScript,
                CardAccountGroupCode = response.CardAccountGroupCode,
                Default = response.Default,
                InstallmentCount = response.InstallmentCount,
                PeriodCount = response.PeriodCount,
                PeriodType = response.PeriodType
            };
        }
    }
}

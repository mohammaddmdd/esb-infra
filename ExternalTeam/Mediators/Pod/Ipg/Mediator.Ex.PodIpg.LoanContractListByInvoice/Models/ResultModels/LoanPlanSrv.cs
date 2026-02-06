using Mediator.Ex.PodIpg.LoanContractListByInvoice.Extentions;

namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResultModels
{
    public class LoanPlanSrv
    {
        public long? Id { get; set; }
        public string Name { get; set; }
        public string Script { get; set; }
        public LoanContractSrv Contract { get; set; }
        public string CreationDate { get; set; }
        public LoanPlanCreatorUserSrv Creator { get; set; }
        public bool? Active { get; set; }
        public decimal? InterestRate { get; set; }
        public string PenaltyScript { get; set; }
        public string CardAccountGroupCode { get; set; }
        public bool? Default { get; set; }
    }

    public class PlanListLoanPlanSrv : LoanPlanSrv
    {
        public static PlanListLoanPlanSrv Set(ResponseResultModels.PlanListLoanPlanSrv planSrv)
        {
            if (planSrv == null)
                return null;

            return new PlanListLoanPlanSrv()
            {
                Id = planSrv.Id,
                Name = planSrv.Name,
                Script = planSrv.Script,
                Active = planSrv.Active,
                CardAccountGroupCode = planSrv.CardAccountGroupCode,
                Contract = LoanContractSrv.Set(planSrv.Contract),
                CreationDate = planSrv.CreationDate.ToSafeStringDateTimeWithoutDefault(),
                Default = planSrv.Default,
                InterestRate = planSrv.InterestRate,
                PenaltyScript = planSrv.PenaltyScript,
                Creator = LoanPlanCreatorUserSrv.Set(planSrv.Creator)
            };
        }
    }

    public class DefaultPlanLoanPlanSrv : LoanPlanSrv
    {
        public static DefaultPlanLoanPlanSrv Set(ResponseResultModels.DefaultPlanLoanPlanSrv planSrv)
        {
            if (planSrv == null)
                return null;

            return new DefaultPlanLoanPlanSrv()
            {
                Id = planSrv.Id,
                Name = planSrv.Name,
                Script = planSrv.Script,
                Active = planSrv.Active,
                CardAccountGroupCode = planSrv.CardAccountGroupCode,
                Contract = LoanContractSrv.Set(planSrv.Contract),
                CreationDate = planSrv.CreationDate.ToSafeStringDateTimeWithoutDefault(),
                Default = planSrv.Default,
                InterestRate = planSrv.InterestRate,
                PenaltyScript = planSrv.PenaltyScript,
                Creator = LoanPlanCreatorUserSrv.Set(planSrv.Creator)
            };
        }
    }
}

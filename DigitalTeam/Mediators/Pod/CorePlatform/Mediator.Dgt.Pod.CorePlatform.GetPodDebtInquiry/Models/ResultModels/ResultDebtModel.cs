using Mediator.Dgt.Pod.CorePlatform.GetPodDebtInquiry.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.GetPodDebtInquiry.Models.ResultModels
{
    public class ResultDebt
    {
        public long? ContractId { get; set; }

        public long? LoanId { get; set; }

        public decimal? DeferredInstallmentAmount { get; set; }

        public long? DeferredInstallmentCount { get; set; }

        public long? Id { get; set; }

        public string ContractName { get; set; }


        public static ResultDebt Create(ResponseDebt data)
        {
            if (data == null)
                return null;

            return new ResultDebt()
            {
                ContractId = data.ContractId,
                LoanId = data.LoanId,
                DeferredInstallmentAmount = data.DeferredInstallmentAmount,
                DeferredInstallmentCount = data.DeferredInstallmentCount,
                Id = data.Id,
                ContractName = data.ContractName
            };
        }
    }
}
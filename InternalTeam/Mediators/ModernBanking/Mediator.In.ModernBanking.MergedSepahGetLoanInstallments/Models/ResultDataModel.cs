using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.MergedSepahGetLoanInstallments.Models
{
    public class ResultDataModel
    {
        public string BankExclusiveStatusCode { get; set; }
        public string BankExclusiveStatusName { get; set; }
        public string TransactionDate { get; set; }
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                BankExclusiveStatusCode = response.BankExclusiveStatusCode,
                BankExclusiveStatusName = response.BankExclusiveStatusName,
                TransactionDate = response.TransactionDate,
                Result = response.Results?.Select(item => new ResultData
                {
                    DueDate = item?.DueDate,
                    InstallmentAmount = item?.InstallmentAmount,
                    InstallmentRatioFromOrigin = item?.InstallmentRatioFromOrigin,
                    InstallmentRatioFromCommission = item?.InstallmentRatioFromCommission,
                    Delay = item?.Delay,
                    PaidAmount = item?.PaidAmount,
                    PaymentDate = item?.PaymentDate
                }).ToList()
            };
        }
    }

    public class ResultData
    {
        public string DueDate { get; set; }
        public string InstallmentAmount { get; set; }
        public string InstallmentRatioFromOrigin { get; set; }
        public string InstallmentRatioFromCommission { get; set; }
        public string Delay { get; set; }
        public string PaidAmount { get; set; }
        public string PaymentDate { get; set; }
    }
}

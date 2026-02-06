
namespace Mediator.In.Core.GetLoanFileInstallmentDetail.Models
{
    public class ResultDataModel
    {
        public string InstallmentCount { get; set; }
        public string PayedInstallmentCount { get; set; }
        public string PostponedInstallmentCount { get; set; }
        public string PayedAmount { get; set; }
        public string DebtRemainingAmount { get; set; }

        public static ResultDataModel Set(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }
            return new ResultDataModel
            {
                InstallmentCount = responseModel.InstallmentCount,
                PayedInstallmentCount = responseModel.PayedInstallmentCount,
                PostponedInstallmentCount = responseModel.PostPonedInstallmentCount,
                PayedAmount = responseModel.PayedAmount,
                DebtRemainingAmount = responseModel.DebtRemainingAmount
            };
        }
    }
}

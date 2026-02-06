using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.CreateloanFile.Models
{
    public class ResultDataModel
    {
        public string FileNumber { get; set; }
        public string FacilityTitle { get; set; }
        public string CurrencyName { get; set; }
        public string CurrencySwiftCode { get; set; }
        public string FileState { get; set; }
        public string FileStatus { get; set; }
        public long CustomerNumber { get; set; }
        public string CustomerName { get; set; }
        public long DebtorAmount { get; set; }
        public long RemainingMainAmount { get; set; }
        public string InstallmentCount { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null || responseModel.LoanFileVOList == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                FileNumber = responseModel.LoanFileVOList.Number,
                FacilityTitle = responseModel.LoanFileVOList.Title,
                CurrencyName = responseModel.LoanFileVOList.CurrencyName,
                CurrencySwiftCode = responseModel.LoanFileVOList.CurrencySwiftCode,
                FileState = responseModel.LoanFileVOList.FileState,
                FileStatus = responseModel.LoanFileVOList.FileStatus,
                CustomerNumber = responseModel.LoanFileVOList.CustomerNumber.ToSafeLong(),
                CustomerName = responseModel.LoanFileVOList.CustomerName,
                DebtorAmount = responseModel.LoanFileVOList.DebtAmount.ToSafeLong(),
                RemainingMainAmount = responseModel.LoanFileVOList.RemainingMainAmount.ToSafeLong(),
                InstallmentCount = responseModel.LoanFileVOList.InstallmentCount,
            };
        }
    }
}


namespace Mediator.In.Core.UnreceiveInstallmentOffline.Models
{
    public class ResultDataModel
    {
        public string FileNumber { get; set; }
        public string Title { get; set; }
        public string InstallmentCount { get; set; }
        public string CurrencyName { get; set; }
        public string CurrencySwiftCode { get; set; }
        public string FileState { get; set; }
        public string FileStatus { get; set; }
        public string CustomerNumber { get; set; }
        public string CustomerName { get; set; }



        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
                return null;

            return new ResultDataModel
            {
                FileNumber = responseModel.LoanFiles.Number,
                Title = responseModel.LoanFiles.Title,
                InstallmentCount = responseModel.LoanFiles.InstallmentCount,
                CurrencyName = responseModel.LoanFiles.CurrencyName,
                CurrencySwiftCode = responseModel.LoanFiles.CurrencySwiftCode,
                FileState = responseModel.LoanFiles.FileState,
                FileStatus = responseModel.LoanFiles.FileStatus,
                CustomerNumber = responseModel.LoanFiles.CustomerNumber,
                CustomerName = responseModel.LoanFiles.CustomerName
            };
        }
    }
}



using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Core.GetBankCertInfo.Models
{
    public class ResultData
    {
        public string DepositNumber { get; set; }
        
        public string CertificationId { get; set; }

        public string AccessNumber { get; set; }

        public string BankID { get; set; }
        
        public string BankName { get; set; }

        public string BranchCode { get; set; }

        public string BranchName { get; set; }

        public long Amount { get; set; }
        
        public string PersianDate { get; set; }

        public string Company { get; set; }

        public string ShebaID { get; set; }
        
        public static ResultData Set(NotRegisterDepositInfoVO response)
        {
            if (response == null)
                return null;

            return new ResultData {
            DepositNumber=response.DepositNumber,
                CertificationId=response.CertificationId,
                AccessNumber=response.AccessNumber,
                BankID=response.BankID,
                BankName=response.BankName,
                BranchCode=response.BranchCode,
                BranchName=response.BranchName,
                Amount=response.Amount.ToSafeLong(),
                PersianDate=response.PersianDate,
                Company=response.Company,
                ShebaID=response.ShebaID
            };
        }
    }
}

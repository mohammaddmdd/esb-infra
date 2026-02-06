namespace Mediator.Ex.Core.GetBankCertInfo.SabteAsnad.Result.Models
{
    public class InternalRequest
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public ResultData ResultData { get; set; }
    }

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
    }    
}

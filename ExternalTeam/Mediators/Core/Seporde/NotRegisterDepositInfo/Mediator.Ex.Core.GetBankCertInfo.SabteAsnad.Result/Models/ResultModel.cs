using Mediator.Ex.Core.GetBankCertInfo.SabteAsnad.Result.Shared;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Core.GetBankCertInfo.SabteAsnad.Result.Models
{
    public class ResultModel
    {
        public string certID { get; set; }
        public string accessno { get; set; }
        public int? bankID { get; set; }
        public string bankName { get; set; }
        public int? branchCode { get; set; }
        public string branchName { get; set; }
        public string amount { get; set; }
        public string persianDate { get; set; }
        public string company { get; set; }
        public string account { get; set; }
        public string shebaID { get; set; }
        public int respCode { get; set; }
        public string message { get; set; }

        internal static ResultModel CreateSuccess(ResultData resultData)
        {
            return new ResultModel
            {
                respCode = (int)RespCodeType.OK,
                message = string.Empty,
                accessno = resultData.AccessNumber,
                account = resultData.DepositNumber,
                amount = resultData.Amount.ToSafeString(),
                bankID = resultData.BankID.ToSafeInt(),
                bankName = resultData.BankName,
                branchCode = resultData.BranchCode.ToSafeInt(),
                branchName = resultData.BranchName,
                certID = resultData.CertificationId,
                company = resultData.Company,
                persianDate = PersianDateTimeHelper.TryParse(resultData.PersianDate, out var datetime) ? datetime.ToString("yyyyMMdd") : string.Empty,
                shebaID = resultData.ShebaID
            };
        }

        internal static ResultModel CreateUnsuccess(RespCodeType respCode, string inputRequestMessage)
        {
            return new ResultModel
            {
                respCode = (int)respCode,
                message = inputRequestMessage,
                accessno = null,
                account = null,
                amount = null,
                bankID = null,
                bankName = null,
                branchCode = null,
                branchName = null,
                certID = null,
                company = null,
                persianDate = null,
                shebaID = null
            };
        }
    }
}

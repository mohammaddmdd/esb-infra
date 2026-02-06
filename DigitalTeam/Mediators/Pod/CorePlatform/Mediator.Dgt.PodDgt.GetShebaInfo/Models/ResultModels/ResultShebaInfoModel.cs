using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodDgt.GetShebaInfo.Models.ResultModels
{
    public class ResultShebaInfo
    {
        public string RequestedIban { get; set; }

        public string ReferenceNumber { get; set; }

        public string AccountNumber { get; set; }

        public string AccountStatus { get; set; }

        public string AccountStatusCode { get; set; }

        public string PaymentCode { get; set; }

        public string PaymentCodeValid { get; set; }

        public string AccountComment { get; set; }

        public string AccountName { get; set; }

        public List<ResultAccountOwner> AccountOwners { get; set; }

        public string DepositAccountNumber { get; set; }

        public string NewAccountState { get; set; }

        public string CustomerType { get; set; }

        internal static ResultShebaInfo Create(Response data)
        {
            if (data.Result == null)
                return null;

            return new ResultShebaInfo()
            {
                RequestedIban = data.Result.RequestedIban,
                AccountNumber = data.Result.AccountNumber,
                AccountStatus = data.Result.AccountStatus,
                AccountStatusCode = data.Result.AccountStatusCode,
                AccountName = data.Result.AccountName,
                ReferenceNumber = data.Result.ReferenceNumber,
                PaymentCode = data.Result.PaymentCode,
                AccountComment = data.Result.AccountComment,
                PaymentCodeValid = data.Result.PaymentCodeValid,
                AccountOwners = data.Result.AccountOwners?.Select(ResultAccountOwner.Create).ToList(),
                DepositAccountNumber = data.Result.DepositAccountNumber,
                NewAccountState = data.Result.NewAccountState,
                CustomerType = data.Result.CustomerType
            };
        }        
    }
}

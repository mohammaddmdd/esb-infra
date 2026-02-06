using Mediator.Dgt.Pod.CorePlatform.ValidatePodAccountTransaction.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.ValidatePodAccountTransaction.Models.ResultModels
{
    public class ResultPodValidationAccount
    {
        public string AccountUsageType { get; set; }

        public string Message { get; set; }

        public bool? Withdrawable { get; set; }

        public bool? Depositable { get; set; }

        public decimal? WithdrawAmount { get; set; }

        public decimal? TotalAmount { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public long? UserId { get; set; }

        public string Iban { get; set; }

        public string DepositNumber { get; set; }

        public string NewAccountState { get; set; }

        public string DepositNumberName { get; set; }

        public bool? ValidForTransaction { get; set; }

        public string Date { get; set; }

        public string ErrorCode { get; set; }

        public ResultMetaData Metadata { get; set; }

        public decimal? Amount { get; set; }

        public string Signature { get; set; }


        public static ResultPodValidationAccount Create(ResponsePodValidationAccount data, ResponseMetaData responseMetaData)
        {
            if (data is null)
                return null;

            return new ResultPodValidationAccount()
            {
                AccountUsageType = data.AccountUsageType,
                Message = data.Message,
                Withdrawable = data.Withdrawable,
                Depositable = data.Depositable,
                WithdrawAmount = data.WithdrawAmount,
                TotalAmount = data.TotalAmount,
                FirstName = data.FirstName,
                LastName = data.LastName,
                UserId = data.UserId,
                Iban = data.Sheba,
                DepositNumber = data.DepositNumber,
                NewAccountState = data.NewAccountState,
                DepositNumberName = data.DepositNumberName,
                ValidForTransaction = data.ValidForTransaction,
                Date = data.Date,
                ErrorCode = data.ErrorCode,
                Metadata = ResultMetaData.Create(responseMetaData),
                Amount = data.Amount,
                Signature = data.Signature
            };

        }
    }
}
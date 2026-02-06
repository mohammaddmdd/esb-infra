using Mediator.Dgt.Pod.CorePlatform.GetDepositInfo.Business.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.GetDepositInfo.Business.Models
{
    public class ResultData
    {
        public List<string> Sign { get; set; }

        public string DepositNumber { get; set; }

        public string Iban { get; set; }

        public string AccountTypeName { get; set; }

        public decimal? WithdrawableAmount { get; set; }

        public decimal? TotalAmount { get; set; }

        public string AccountState { get; set; }

        public string DepositType { get; set; }

        public static ResultData Create(ResponseData response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                AccountTypeName = response.AccountType?.Description,
                AccountState = response.AccountStatus?.Description,
                Iban = response.Iban,
                DepositNumber = response.AccountNum,
                DepositType = "TRADITIONAL_ACCOUNT",
                TotalAmount = response.ActualAmount,
                WithdrawableAmount = response.AvailableAmount
                


            };
        }


    }
}

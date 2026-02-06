using Mediator.Dgt.Pod.CorePlatform.GetCustomerAccounts.Business.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.GetCustomerAccounts.Business.Models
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
                AccountTypeName = response.CustomerAccounts[0].AccountTypeName,
                AccountState = response.CustomerAccounts[0].AccountState,
                Iban = response.CustomerAccounts[0].DepositIban,
                DepositNumber = response.CustomerAccounts[0].DepositNumber,
                DepositType = "POD_ACCOUNT",
                TotalAmount = response.CustomerAccounts[0].TotalAmount,
                WithdrawableAmount = response.CustomerAccounts[0].WithdrawableAmount

            };
        }


    }
}

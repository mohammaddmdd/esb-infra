using Mediator.Ex.Pod.PodTransfer.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Pod.PodTransfer.Models.ResultModels
{
    public class ResultCustomerAccount
    {
        public string AccountNumber { get; set; }

        public string DepositAccountNumber { get; set; }

        public string DepositAccountNumberName { get; set; }

        public string Name { get; set; }

        public decimal? Amount { get; set; }

        public decimal? WithdrawableAmount { get; set; }

        public string Sheba { get; set; }

        public bool? Blocked { get; set; }

        public bool? Cartable { get; set; }

        internal static ResultCustomerAccount Create(ResponseCustomerAccount data)
        {
            if (data == null)
                return null;

            return new ResultCustomerAccount()
            {
                AccountNumber = data.AccountNumber,
                DepositAccountNumber = data.DepositAccountNumber,
                DepositAccountNumberName = data.DepositAccountNumberName,
                Name = data.Name,
                Amount = data.Amount,
                WithdrawableAmount = data.WithdrawableAmount,
                Sheba = data.Sheba,
                Blocked = data.Blocked,
                Cartable = data.Cartable
            };
        }
    }
}

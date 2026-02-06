using Mediator.Dgt.In.DepositInfoByCardNumber.AccountInfoLight.Models.ResultModels;

namespace Mediator.Dgt.In.DepositInfoByCardNumber.AccountInfoLight.Models
{
    public class ResultData
    {
        public string Iban { get; set; }

        public string AccountNumber { get; set; }

        public string AccountTitle { get; set; }

        public decimal? AvailableAmount { get; set; }

        public ResultAccountType AccountType { get; set; }

        public List<ResultCustomerPortion> CustomerPortions { get; set; }

        public static ResultData Create(ResponseData response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultData
            {
                Iban = response.Iban,
                AccountNumber = response.AccountNum,
                AccountTitle = response.AccountTitle,
                AvailableAmount = response.AvailableAmount,
                AccountType = ResultAccountType.Create(response.AccountType),
                CustomerPortions = response.CustomerPortions.Select(cp => ResultCustomerPortion.Create(cp)).ToList()
            };
        }
    }
}

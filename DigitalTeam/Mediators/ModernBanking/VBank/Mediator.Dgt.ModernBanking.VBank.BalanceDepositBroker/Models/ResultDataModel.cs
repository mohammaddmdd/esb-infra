namespace Mediator.Dgt.ModernBanking.VBank.BalanceDepositBroker.Models
{
    public class ResultData
    {
        public decimal? CurrentAmount { get; set; }

        public decimal? CurrentWithdrawableAmount { get; set; }

        public string CurrencySwiftCode { get; set; }

        public string CurrencyISOCode { get; set; }

        public string CurrencyName { get; set; }

        public static ResultData Create(SuccessResponse data)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                CurrentAmount = data.CurrentAmount,
                CurrentWithdrawableAmount = data.CurrentWithdrawableAmount,
                CurrencyISOCode = data.CurrencyISOCode,
                CurrencyName = data.CurrencyName,
                CurrencySwiftCode = data.CurrencySwiftCode
            };
        }
    }
}
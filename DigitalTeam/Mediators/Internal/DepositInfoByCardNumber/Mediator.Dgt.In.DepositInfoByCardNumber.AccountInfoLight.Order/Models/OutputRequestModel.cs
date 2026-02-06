namespace Mediator.Dgt.In.DepositInfoByCardNumber.AccountInfoLight.Order.Models
{
    public class OutputRequest
    {
        public string DepositNumberOrIBAN { get; set; }

        public static OutputRequest Create(Result result)
        {
            if (result == null)
            {
                return null;
            }

            return new OutputRequest
            {
                DepositNumberOrIBAN = result.MainAccountNumber
            };
        }
    }
}

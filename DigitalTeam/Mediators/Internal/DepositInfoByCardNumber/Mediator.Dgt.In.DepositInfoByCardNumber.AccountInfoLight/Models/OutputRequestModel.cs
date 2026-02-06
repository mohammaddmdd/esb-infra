namespace Mediator.Dgt.In.DepositInfoByCardNumber.AccountInfoLight.Models
{
    public class OutputRequest
    {
        public string DepositNumberOrIBAN { get; set; }

        public static OutputRequest Create(InputRequest request)
        {
            if (request == null)
            {
                return null;
            }

            return new OutputRequest
            {
                DepositNumberOrIBAN = request.DepositNumberOrIBAN
            };
        }
    }
}

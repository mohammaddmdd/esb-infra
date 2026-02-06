using Mediator.Ex.In.Core.GetAccountInfoLight.Order.Shared;

namespace Mediator.Ex.In.Core.GetAccountInfoLight.Order.Models
{
    public class OutputRequest
    {
        public string DepositNumberOrIBAN { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (string.IsNullOrWhiteSpace(inputRequest?.AccountNumber))
                return null;

            return new OutputRequest
            {
                DepositNumberOrIBAN = $"{MediatorConst.IR}{inputRequest.AccountNumber}"
            };
        }
    }
}

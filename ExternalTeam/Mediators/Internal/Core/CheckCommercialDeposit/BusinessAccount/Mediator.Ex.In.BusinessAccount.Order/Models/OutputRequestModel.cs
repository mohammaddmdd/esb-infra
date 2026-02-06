
namespace Mediator.Ex.In.BusinessAccount.Order.Models
{
    public class OutputRequest
    {
        public string DepositNumberOrIban { get; set; }

        internal static OutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest()
            {
                DepositNumberOrIban = inputRequest.ShebaID
            };
        }
    }
}

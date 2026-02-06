
namespace Mediator.Ex.In.BusinessAccount.Result.Models
{
    public class OutputRequest
    {
        public string DepositNumberOrIban { get; set; }

        public static OutputRequest Set(string depositNumberOrIban)
        {
            if (string.IsNullOrEmpty(depositNumberOrIban)) return null;

            return new OutputRequest
            {
                DepositNumberOrIban =depositNumberOrIban
            };
        }
    }
}


namespace Test.Unit.Mediators.Internal.Core.CheckCommercialDeposit.BusinessAccount.BusinessAccountResult.Models
{
    public class OutputRequestTest
    {
        public string DepositNumberOrIban { get; set; }

        public static OutputRequestTest Set(string depositNumberOrIban)
        {
            if (string.IsNullOrEmpty(depositNumberOrIban)) return null;

            return new OutputRequestTest
            {
                DepositNumberOrIban = depositNumberOrIban
            };
        }
    }
}

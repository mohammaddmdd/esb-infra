namespace Test.Unit.Mediators.Internal.Core.CheckCommercialDeposit.BusinessAccount.BusinessAccountOrder.Models
{
    public class OutputRequestTest
    {
        public string DepositNumberOrIban { get; set; }

        internal static OutputRequestTest Set(InputRequestTest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequestTest()
            {
                DepositNumberOrIban = inputRequest.ShebaID
            };
        }
    }
}

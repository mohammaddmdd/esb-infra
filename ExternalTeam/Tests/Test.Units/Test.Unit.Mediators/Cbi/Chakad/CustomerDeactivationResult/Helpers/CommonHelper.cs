using Mediator.Ex.Chakad.CustomerDeactivation.Result.Shared;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerDeactivationResult.Helpers
{
    public class CommonHelper
    {
        public static int GetCustomerType(string customerType)
        {
            if (string.IsNullOrWhiteSpace(customerType))
                return 0;

            if (customerType == CustomerDeactivationConst.RealCustomer) return 1;
            else if (customerType == CustomerDeactivationConst.LegalCustomer) return 2;
            else if (customerType == CustomerDeactivationConst.ForeignRealCustomer) return 3;
            else if (customerType == CustomerDeactivationConst.ForeignLegalCustomer) return 4;
            else return 0;
        }
    }
}

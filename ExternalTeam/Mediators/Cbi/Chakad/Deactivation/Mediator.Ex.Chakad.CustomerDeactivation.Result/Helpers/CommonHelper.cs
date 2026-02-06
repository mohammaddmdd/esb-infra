using Mediator.Ex.Chakad.CustomerDeactivation.Result.Shared;

namespace Mediator.Ex.Chakad.CustomerDeactivation.Result.Helpers
{
    public class CommonHelper
    {
        public static int GetCustomerType(string customerType)
        {
            if (string.IsNullOrWhiteSpace(customerType))
                return 0;

            if (customerType == CustomerDeactivationConst.RealCustomer) return (int)CustomerType.RealCustomer;
            else if (customerType == CustomerDeactivationConst.LegalCustomer) return (int)CustomerType.LegalCustomer;
            else if (customerType == CustomerDeactivationConst.ForeignRealCustomer) return (int)CustomerType.ForeignRealCustomer;
            else if (customerType == CustomerDeactivationConst.ForeignLegalCustomer) return (int)CustomerType.ForeignLegalCustomer;
            else return 0;
        }
    }
}

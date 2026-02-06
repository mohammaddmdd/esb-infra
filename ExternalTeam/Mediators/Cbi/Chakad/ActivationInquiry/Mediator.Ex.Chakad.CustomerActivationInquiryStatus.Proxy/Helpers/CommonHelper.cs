using Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Proxy.Shares;

namespace Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Proxy.Helpers
{
    public class CommonHelper
    {
        public static int GetCustomerType(string customerType)
        {
            if (string.IsNullOrWhiteSpace(customerType))
                return 0;

            if (customerType == MediatorConst.RealCustomer) return (int)CustomerType.RealCustomer;
            else if (customerType == MediatorConst.LegalCustomer) return (int)CustomerType.LegalCustomer;
            else if (customerType == MediatorConst.ForeignRealCustomer) return (int)CustomerType.ForeignRealCustomer;
            else if (customerType == MediatorConst.ForeignLegalCustomer) return (int)CustomerType.ForeignLegalCustomer;
            else return 0;
        }
    }
}

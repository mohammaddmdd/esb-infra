using Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusResult.Shared;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusResult.Helpers
{
    public class CommonHelper
    {
        public static int GetCustomerType(string customerType)
        {
            if (string.IsNullOrWhiteSpace(customerType)) 
                return 0;

            if (customerType == MediatorConstTest.RealCustomer) return 1;
            else if (customerType == MediatorConstTest.LegalCustomer) return 2;
            else if (customerType == MediatorConstTest.ForeignRealCustomer) return 3;
            else if (customerType == MediatorConstTest.ForeignLegalCustomer) return 4;
            else return 0;
        }
    }
}

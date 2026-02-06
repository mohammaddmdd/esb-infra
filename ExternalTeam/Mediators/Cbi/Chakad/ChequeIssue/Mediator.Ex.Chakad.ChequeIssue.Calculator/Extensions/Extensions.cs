using Mediator.Ex.Chakad.ChequeIssue.Calculator.Enums;

namespace Mediator.Ex.Chakad.ChequeIssue.Calculator.Extensions
{
    public static class Extensions
    {
        public static int ToIdType(this string customerType)
        {
            if (customerType == "RealCustomer")
                return (int)CustomerType.RealCustomer;
            else if (customerType == "LegalCustomer")
                return (int)CustomerType.LegalCustomer;
            else if (customerType == "ForeignRealCustomer")
                return (int)CustomerType.ForeignRealCustomer;
            else if (customerType == "ForeignLegalCustomer")
                return (int)CustomerType.ForeignLegalCustomer;
            else
                return 0;
        }
    }
}
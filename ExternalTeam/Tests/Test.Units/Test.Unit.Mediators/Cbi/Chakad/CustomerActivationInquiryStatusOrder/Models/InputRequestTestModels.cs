
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusOrder.Models
{
    public class InputRequestTest
    {
        public List<string> CustomerNumbers { get; set; }
        public List<string> NationalCodes { get; set; }

    }

    public class SearchCustomerByNumberInputRequestTest
    {
        public string CustomerNumber { get; set; }
        public string NationalCode { get; set; }

        public static SearchCustomerByNumberInputRequestTest Create(string customerNumber,string nationalCode)
        {
            if (string.IsNullOrWhiteSpace(nationalCode)&& string.IsNullOrWhiteSpace(customerNumber)) return null;
            return new SearchCustomerByNumberInputRequestTest
            {
                NationalCode = nationalCode,
                CustomerNumber = customerNumber
            };
        }
    }
}

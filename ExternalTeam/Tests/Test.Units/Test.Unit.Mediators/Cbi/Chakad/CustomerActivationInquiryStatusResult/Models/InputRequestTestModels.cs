using System.Collections.Generic;
using System.Linq;
using Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusResult.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusResult.Models
{
    public class CustomerInquiryStatusInputRequestTest
    {
        public List<CustomerTest> Customers { get; set; }
        public static CustomerInquiryStatusInputRequestTest Create(List<CustomerTest> customers)
        {
            if (customers == null || !customers.Any()) return null;
            return new CustomerInquiryStatusInputRequestTest
            {
                Customers = customers
            };
        }
    }
}

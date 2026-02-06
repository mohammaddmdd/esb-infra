using System.Collections.Generic;
using System.Linq;
using Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Result.Models.SubModels;

namespace Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Result.Models
{
    public class CustomerInquiryStatusInputRequest
    {
        public List<Customer> Customers { get; set; }
        public static CustomerInquiryStatusInputRequest Create(List<Customer> customers)
        {
            if (customers == null || !customers.Any()) return null;
            return new CustomerInquiryStatusInputRequest
            {
                Customers = customers
            };
        }
    }
}

using Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Proxy.SubModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Proxy.Models
{
    public class Result
    {
        public List<Customer> Customers { get; set; }
        public static Result Create(List<Customer> customers)
        {
            if (customers == null || !customers.Any()) return null;
            return new Result
            {
                Customers = customers
            };
        }
    }
}

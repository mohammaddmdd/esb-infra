using Mediator.Ex.In.Ahkam.AccountInquiry.Inquiry.Result.Helpers;
using Mediator.Ex.In.Ahkam.AccountInquiry.Inquiry.Result.Models.Results; 

namespace Mediator.Ex.In.Ahkam.AccountInquiry.Inquiry.Result.Models
{
    public class Person
    {
        public int PersonType { get; set; }
        public string PersonCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int OwnerPercent { get; set; }
        internal static Person Create(Customer customer, int ownerPercent)
        {
            if (customer == null) return null;
            return new Person
            {
                FirstName = customer.FirstName ?? string.Empty,
                LastName = customer.LastName ?? customer.NameDescPe ?? customer.Name ?? string.Empty,
                PersonType = CommonHelper.GetPersonType(customer),
                PersonCode = CommonHelper.GetPersonCode(customer),
                OwnerPercent = ownerPercent
            };
        }
    }
}

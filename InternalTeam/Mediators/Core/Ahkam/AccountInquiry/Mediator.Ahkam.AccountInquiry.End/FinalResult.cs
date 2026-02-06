using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ahkam.AccountInquiry.End
{
    class AccountInquiryResponse
    {
        public decimal TotalBalance { get; set; }
        public decimal AvailableBalance { get; set; }
        public int AccountStatus { get; set; }
        public List<Person> Persons { get; set; }
    }
    class Person
    {
        public int PersonType { get; set; }
        public string PersonCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int OwnerPercent { get; set; }
    }

}
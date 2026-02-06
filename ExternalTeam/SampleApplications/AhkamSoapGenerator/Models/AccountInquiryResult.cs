using System;
using System.Collections.Generic;
using System.Text;

namespace AhkamSoapGenerator.Models
{
    public class AccountInquiryResult 
    {
        public decimal TotalBalance { get; set; }
        public decimal AvailableBalance { get; set; }
        public int AccountStatus { get; set; }
        public List<Person> Persons { get; set; }
    }
    public class Person
    {
        public int PersonType { get; set; }
        public string PersonCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int OwnerPercent { get; set; }
    }
}

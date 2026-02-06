using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Fida.GetLegalPerson
{

    public class RegistrationCountry
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public object PersianName { get; set; }
    }

    public class ContactInformation
    {
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
    }

    public class ResponseObject
    {
        public string PersianName { get; set; }
        public string LatinName { get; set; }
        public string ShortName { get; set; }
        public string RegisterNumber { get; set; }
        public string RegisterDate { get; set; }
        public string OrganizationType { get; set; }
        public string OwnerType { get; set; }
        public string ActivityType { get; set; }
        public RegistrationCountry RegistrationCountry { get; set; }
        public ContactInformation ContactInformation { get; set; }
    }
    public class ResponseMessage
    {
        public string Message { get; set; }
    }
}

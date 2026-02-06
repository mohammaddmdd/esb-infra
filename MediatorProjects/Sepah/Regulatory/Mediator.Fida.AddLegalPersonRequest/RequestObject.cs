using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Fida.AddLegalPersonRequest
{
    public class Address
    {
        public string CountryId { get; set; }
        public string City { get; set; }
        public string AddressDescription { get; set; }
        public string PhoneNumber { get; set; }
        public string PostalCode { get; set; }
    }

    public class RequestObject
    {
        public string PersianName { get; set; }
        public string LatinName { get; set; }
        public string RegisterNumber { get; set; }
        public string RegisterDate { get; set; }
        public string RegistrationCountryId { get; set; }
        public string NationalityId { get; set; }
        public string OrganizationTypeId { get; set; }
        public string OwnerTypeId { get; set; }
        public string ActivityTypeId { get; set; }
        public string Description { get; set; }
        public Address Address { get; set; }
        public List<string> Attachments { get; set; }
    }
    public class ResponseMessage
    {
        public string Message { get; set; }
    }
}

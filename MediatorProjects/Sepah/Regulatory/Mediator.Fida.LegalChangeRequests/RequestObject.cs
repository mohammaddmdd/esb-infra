using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Fida.LegalChangeRequests
{
    public class Address
    {
        public string addressDescription { get; set; }
        public string city { get; set; }
        public long countryId { get; set; }
        public string phoneNumber { get; set; }
        public string postalCode { get; set; }
    }
    public class RequestObject
    {
        public long privateId { get; set; }
        public string description { get; set; }
        public string persianName { get; set; }
        public string latinName { get; set; }
        public long nationalityId { get; set; }
        public long organizationTypeId { get; set; }
        public long ownerTypeId { get; set; }
        public DateTime registerDate { get; set; }
        public string registerNumber { get; set; }
        public long registrationCountryId { get; set; }
        public List<string> attachments { get; set; }
        public long activityTypeId { get; set; }
        public Address address { get; set; }
    }
    public class ResponseMessage
    {
        public string Message { get; set; }
    }
}

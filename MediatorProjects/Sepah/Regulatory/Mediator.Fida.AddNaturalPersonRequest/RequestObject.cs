using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Fida.AddNaturalPersonRequest
{
    public class IdentificationDocument
    {
        public string IdentificationDocumentTypeId { get; set; }
        public string Number { get; set; }
        public string IssueDate { get; set; }
        public string ExpirationDate { get; set; }
        public string Description { get; set; }
        public List<string> Photos { get; set; }
    }

    public class RequestObject
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string GenderId { get; set; }
        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public string AncestorName { get; set; }
        public string BirthDate { get; set; }
        public string BirthPlaceCountryId { get; set; }
        public string CityOfBirth { get; set; }
        public string NationalityId { get; set; }
        public string MaritalStatusId { get; set; }
        public string RequestEventDate { get; set; }
        public string Description { get; set; }
        public string Photo { get; set; }
        public IdentificationDocument IdentificationDocument { get; set; }
    }
    public class ResponseMessage
    {
        public string Message { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Fida.IndividualChangeRequests
{
    public class RequestObject
    {
        public string PersianFirstName { get; set; }
        public string PersianLastName { get; set; }
        public string PersianFatherName { get; set; }
        public string PersianMotherName { get; set; }
        public string PersianAncestorName { get; set; }
        public string LatinFirstName { get; set; }
        public string LatinLastName { get; set; }
        public string LatinFatherName { get; set; }
        public string LatinMotherName { get; set; }
        public string LatinAncestorName { get; set; }
        public string GenderId { get; set; }
        public string BirthDate { get; set; }
        public string BirthPlaceCountryId { get; set; }
        public string CityOfBirth { get; set; }
        public string NationalityId { get; set; }
        public string MaritalStatusId { get; set; }
        public string Photo { get; set; }
        public string RequestEventDate { get; set; }
        public string Description { get; set; }
        public IdentificationDocument IdentificationDocument { get; set; }
    }


    public class IdentificationDocument
    {
        public string TypeId { get; set; }
        public string Number { get; set; }
        public string IssueDate { get; set; }
        public string ExpirationDate { get; set; }
        public string Description { get; set; }
        public List<string> Photos { get; set; }
    }
}

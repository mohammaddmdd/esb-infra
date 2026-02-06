using Newtonsoft.Json;
using System;

namespace Mediator.Fida.GetNaturalPerson
{
    public class ResponseObject 
    {
        public string PersianFirstName { get; set; }
        public string PersianLastName { get; set; }
        public string Gender { get; set; }
        public string PersianFatherName { get; set; }
        public string AncestorName { get; set; }
        public DateTime? BirthDate { get; set; }
        public BirthPlaceCountry BirthPlaceCountry { get; set; }
        public string CityOfBirth { get; set; }
        public Nationality Nationality { get; set; }
        public object Photo { get; set; }
        public string LatinFirstName { get; set; }
        public string LatinLastName { get; set; }
        public string LatinFatherName { get; set; }
        public IdentificationDocument IdentificationDocument { get; set; }        
    }

    public class BirthPlaceCountry
    {
        public long? Id { get; set; }
        public string Title { get; set; }
    }

    public class Nationality
    {
        public long? Id { get; set; }
        public string Title { get; set; }
    }

    public class Type
    {
        public long? Id { get; set; }
        public string Title { get; set; }
    }

    public class IdentificationDocument
    {
        public string Number { get; set; }
        public DateTime? IssueDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string Description { get; set; }
        public Type Type { get; set; }
    }

    public class ResponseMessage
    {
        [JsonProperty(Required = Required.Always)]
        public string Message { get; set; }
    }

}


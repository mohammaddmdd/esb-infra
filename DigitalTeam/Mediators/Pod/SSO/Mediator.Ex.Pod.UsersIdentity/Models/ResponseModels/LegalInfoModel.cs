using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Pod.UsersIdentity.Models.ResponseModels
{
    public class ResponseLegalInfo
    {
        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("deathStatus")]
        public string DeathStatus { get; set; }

        [JsonProperty("birthDate")]
        public string BirthDate { get; set; }

        [JsonProperty("deathDate")]
        public string DeathDate { get; set; }

        [JsonProperty("fatherName")]
        public string FatherName { get; set; }

        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("identifierNumber")]
        public string IdentifierNumber { get; set; }

        [JsonProperty("identifierSerial")]
        public string IdentifierSerial { get; set; }

        [JsonProperty("identifierSeri")]
        public string IdentifierSeri { get; set; }

        [JsonProperty("postalCode")]
        public long? PostalCode { get; set; }

        [JsonProperty("postalCodeDescription")]
        public string PostalCodeDescription { get; set; }

        [JsonProperty("inquiryDate")]
        public string InquiryDate { get; set; }

        [JsonProperty("bookNo")]
        public long? BookNo { get; set; }

        [JsonProperty("bookRow")]
        public long? BookRow { get; set; }

        [JsonProperty("officeCode")]
        public long? OfficeCode { get; set; }

        [JsonProperty("officeName")]
        public string OfficeName { get; set; }

        [JsonProperty("shahabCode")]
        public string ShahabCode { get; set; }

        [JsonProperty("persianFirstName")]
        public string PersianFirstName { get; set; }

        [JsonProperty("persianLastName")]
        public string PersianLastName { get; set; }

        [JsonProperty("persianFatherName")]
        public string PersianFatherName { get; set; }

        [JsonProperty("ancestorName")]
        public string AncestorName { get; set; }

        [JsonProperty("birthPlaceCountry")]
        public string BirthPlaceCountry { get; set; }

        [JsonProperty("cityOfBirth")]
        public string CityOfBirth { get; set; }

        [JsonProperty("nationality")]
        public string Nationality { get; set; }

        [JsonProperty("latinFirstName")]
        public string LatinFirstName { get; set; }

        [JsonProperty("latinLastName")]
        public string LatinLastName { get; set; }

        [JsonProperty("latinFatherName")]
        public string LatinFatherName { get; set; }

        [JsonProperty("identificationNumber")]
        public string IdentificationNumber { get; set; }

        [JsonProperty("identificationIssueDate")]
        public string IdentificationIssueDate { get; set; }

        [JsonProperty("identificationExpirationDate")]
        public string IdentificationExpirationDate { get; set; }

        [JsonProperty("identificationDescription")]
        public string IdentificationDescription { get; set; }

        [JsonProperty("identificationType")]
        public string IdentificationType { get; set; }
    }
}

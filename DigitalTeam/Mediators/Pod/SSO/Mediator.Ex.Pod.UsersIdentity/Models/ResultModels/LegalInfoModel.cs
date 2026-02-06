using Mediator.Ex.Pod.UsersIdentity.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Pod.UsersIdentity.Models.ResultModels
{
    public class ResultLegalInfo
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string DeathStatus { get; set; }

        public string BirthDate { get; set; }

        public string DeathDate { get; set; }

        public string FatherName { get; set; }

        public string Gender { get; set; }

        public string NationalCode { get; set; }

        public string IdentifierNumber { get; set; }

        public string IdentifierSerial { get; set; }

        public string IdentifierSeri { get; set; }

        public long? PostalCode { get; set; }

        public string PostalCodeDescription { get; set; }

        public string InquiryDate { get; set; }

        public long? BookNo { get; set; }

        public long? BookRow { get; set; }
               
        public long? OfficeCode { get; set; }

        public string OfficeName { get; set; }

        public string ShahabCode { get; set; }

        public string PersianFirstName { get; set; }

        public string PersianLastName { get; set; }

        public string PersianFatherName { get; set; }

        public string AncestorName { get; set; }

        public string BirthPlaceCountry { get; set; }

        public string CityOfBirth { get; set; }

        public string Nationality { get; set; }

        public string LatinFirstName { get; set; }

        public string LatinLastName { get; set; }

        public string LatinFatherName { get; set; }

        public string IdentificationNumber { get; set; }

        public string IdentificationIssueDate { get; set; }

        public string IdentificationExpirationDate { get; set; }

        public string IdentificationDescription { get; set; }

        public string IdentificationType { get; set; }

        public static ResultLegalInfo Set(ResponseLegalInfo response)
        {
            if (response == null)
                return null;

            return new ResultLegalInfo()
            {
                AncestorName = response.AncestorName,
                NationalCode = response.NationalCode,
                Gender = response.Gender,
                FatherName = response.FatherName,
                BirthDate = response.BirthDate,
                BirthPlaceCountry = response.BirthPlaceCountry,
                BookNo = response.BookNo,
                BookRow = response.BookRow,
                CityOfBirth = response.CityOfBirth,
                DeathDate = response.DeathDate,
                DeathStatus = response.DeathStatus,
                FirstName = response.FirstName,
                IdentificationDescription = response.IdentificationDescription,
                IdentificationExpirationDate = response.IdentificationExpirationDate,
                IdentificationIssueDate = response.IdentificationIssueDate,
                IdentificationNumber = response.IdentificationNumber,
                IdentificationType = response.IdentificationType,
                IdentifierNumber = response.IdentifierNumber,
                IdentifierSeri = response.IdentifierSeri,
                IdentifierSerial = response.IdentifierSerial,
                InquiryDate = response.InquiryDate,
                LastName = response.LastName,
                LatinFatherName = response.LatinFatherName,
                LatinFirstName = response.LatinFirstName,
                LatinLastName = response.LatinLastName,
                Nationality = response.Nationality,
                OfficeCode = response.OfficeCode,
                OfficeName = response.OfficeName,
                PersianFatherName = response.PersianFatherName,
                PersianFirstName = response.PersianFirstName,
                PersianLastName = response.PersianLastName,
                PostalCode = response.PostalCode,
                PostalCodeDescription = response.PostalCodeDescription,
                ShahabCode = response.ShahabCode
            };
        }
    }
}

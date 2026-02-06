using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.IranianRanking.GetCreditScoreCalcReport.Models.SubModels
{
    #region Response

    public class PersonInformationResponse
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }

        [JsonProperty("contacts")]
        public List<ContactResponse> Contacts { get; set; }

        [JsonProperty("hasBlockedContract")]
        public bool? HasBlockedContract { get; set; }

        [JsonProperty("dateOfBirth")]
        public string DateOfBirth { get; set; }

        [JsonProperty("family")]
        public string Family { get; set; }

        [JsonProperty("fatherName")]
        public string FatherName { get; set; }

        [JsonProperty("maritalStatus")]
        public string MaritalStatus { get; set; }

        [JsonProperty("placeOfBirth")]
        public string PlaceOfBirth { get; set; }

        [JsonProperty("sex")]
        public string Sex { get; set; }

        [JsonProperty("companyType")]
        public string CompanyType { get; set; }

        [JsonProperty("registrationNumber")]
        public string RegistrationNumber { get; set; }
    }

    #endregion

    #region Result

    public class PersonInformationResult
    {
        public string Name { get; set; }

        public string NationalCode { get; set; }

        public string Address { get; set; }

        public List<ContactResult> Contacts { get; set; }

        public bool? HasBlockedContract { get; set; }
    }

    public class RealPersonInformationResult : PersonInformationResult
    {
        public string DateOfBirth { get; set; }

        public string Family { get; set; }

        public string FatherName { get; set; }

        public string MaritalStatus { get; set; }

        public string PlaceOfBirth { get; set; }

        public string Sex { get; set; }

        public static RealPersonInformationResult Set(PersonInformationResponse personInformation)
        {
            if (personInformation is null) return null;

            return new RealPersonInformationResult
            {
                Address = personInformation.Address,
                Contacts = personInformation.Contacts != null && personInformation.Contacts.Any() ? personInformation.Contacts.Select(ContactResult.Set).ToList() : null,
                DateOfBirth = personInformation.DateOfBirth,
                Family = personInformation.Family,
                FatherName = personInformation.FatherName,
                HasBlockedContract = personInformation.HasBlockedContract,
                MaritalStatus = personInformation.MaritalStatus,
                Name = personInformation.Name,
                NationalCode = personInformation.NationalCode,
                PlaceOfBirth = personInformation.PlaceOfBirth,
                Sex = personInformation.Sex,
            };
        }
    }

    public class LegalPersonInformationResult : PersonInformationResult
    {
        public string CompanyType { get; set; }

        public string RegistrationNumber { get; set; }

        public static LegalPersonInformationResult Set(PersonInformationResponse personInformation)
        {
            if (personInformation is null) return null;

            return new LegalPersonInformationResult
            {
                Address = personInformation.Address,
                CompanyType = personInformation.CompanyType,
                Contacts = personInformation.Contacts != null && personInformation.Contacts.Any() ? personInformation.Contacts.Select(ContactResult.Set).ToList() : null,
                HasBlockedContract = personInformation.HasBlockedContract,
                Name = personInformation.Name,
                NationalCode = personInformation.NationalCode,
                RegistrationNumber = personInformation.RegistrationNumber,
            };
        }
    }

    #endregion
}

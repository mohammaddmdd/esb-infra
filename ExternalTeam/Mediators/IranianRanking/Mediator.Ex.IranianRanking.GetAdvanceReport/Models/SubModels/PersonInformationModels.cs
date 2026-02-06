using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.IranianRanking.GetAdvanceReport.Models.SubModels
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

    public abstract class SamePersonInformationResult
    {
        public string Name { get; set; }
        public string NationalCode { get; set; }
        public string Address { get; set; }
        public List<ContactResult> Contacts { get; set; }
        public bool? HasBlockedContract { get; set; }
    }

    public class RealPersonInformationResult : SamePersonInformationResult
    {
        public string DateOfBirth { get; set; }
        public string Family { get; set; }
        public string FatherName { get; set; }
        public string MaritalStatus { get; set; }
        public string PlaceOfBirth { get; set; }
        public string Sex { get; set; }

        public static RealPersonInformationResult Set(PersonInformationResponse personInformationResponse)
        {
            if (personInformationResponse is null)
                return null;

            return new RealPersonInformationResult()
            {
                Name = personInformationResponse.Name,
                Address = personInformationResponse.Address,
                Contacts = personInformationResponse.Contacts != null && personInformationResponse.Contacts.Any() ? personInformationResponse.Contacts.Select(ContactResult.Set).ToList() : null,
                DateOfBirth = personInformationResponse.DateOfBirth,
                Family = personInformationResponse.Family,
                FatherName = personInformationResponse.FatherName,
                HasBlockedContract = personInformationResponse.HasBlockedContract,
                MaritalStatus = personInformationResponse.MaritalStatus,
                NationalCode = personInformationResponse.NationalCode,
                PlaceOfBirth = personInformationResponse.PlaceOfBirth,
                Sex = personInformationResponse.Sex
            };
        }
    }

    public class LegalPersonInformationResult : SamePersonInformationResult
    {
        public string CompanyType { get; set; }
        public string RegistrationNumber { get; set; }

        public static LegalPersonInformationResult Set(PersonInformationResponse personInformationResponse)
        {
            if (personInformationResponse is null)
                return null;

            return new LegalPersonInformationResult()
            {
                Name = personInformationResponse.Name,
                Address = personInformationResponse.Address,
                Contacts = personInformationResponse.Contacts != null && personInformationResponse.Contacts.Any() ? personInformationResponse.Contacts.Select(ContactResult.Set).ToList() : null,
                NationalCode = personInformationResponse.NationalCode,
                HasBlockedContract = personInformationResponse.HasBlockedContract,
                CompanyType = personInformationResponse.CompanyType,
                RegistrationNumber = personInformationResponse.RegistrationNumber
            };
        }
    }

    #endregion
}

using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.IranianRanking.GetBasicReport.Models.SubModels
{
    #region RESPONSE

    public class PersonInformationResponse
    {
        public string Name { get; set; }

        public string NationalCode { get; set; }

        public string Address { get; set; }

        public List<ContactResponse> Contacts { get; set; }

        public bool? HasBlockedContract { get; set; }

        public string DateOfBirth { get; set; }

        public string Family { get; set; }

        public string FatherName { get; set; }

        public string MaritalStatus { get; set; }

        public string PlaceOfBirth { get; set; }

        public string Sex { get; set; }

        public string CompanyType { get; set; }

        public string RegistrationNumber { get; set; }
    }
  
    #endregion

    #region RESULT

    public class PersonInformationResult
    {
        public string Name { get; set; }

        public string NationalCode { get; set; }

        public string Address { get; set; }

        public List<ContactResult> Contacts { get; set; }

        public bool? HasBlockedContract { get; set; }
        
        public static List<ContactResult> GetContactResult(List<ContactResponse> contacts)
        {
            var contactResults = new List<ContactResult>();
            if (contacts != null && contacts.Any())
            {
                contacts.ForEach(x =>
                {
                    contactResults.Add(ContactResult.Create(x));
                }
               );
            }
            else
                contactResults = null;
            return contactResults;
        }

    }

    public class PersonInformationResultRealPerson: PersonInformationResult
    {
        public string DateOfBirth { get; set; }

        public string Family { get; set; }

        public string FatherName { get; set; }

        public string MaritalStatus { get; set; }

        public string PlaceOfBirth { get; set; }

        public string Sex { get; set; }

        public static PersonInformationResultRealPerson Create(PersonInformationResponse personInformation)
        {
            if (personInformation == null) return null;

            return new PersonInformationResultRealPerson
            {
                Address = personInformation.Address,
                Contacts = GetContactResult(personInformation.Contacts),
                DateOfBirth = personInformation.DateOfBirth,
                Family = personInformation.Family,
                FatherName = personInformation.FatherName,
                HasBlockedContract = personInformation.HasBlockedContract,
                MaritalStatus = personInformation.MaritalStatus,
                Name = personInformation.Name,
                NationalCode = personInformation.NationalCode,
                PlaceOfBirth = personInformation.PlaceOfBirth,
                Sex = personInformation.Sex
            };
        }

    }

    public class PersonInformationResultLegalPerson : PersonInformationResult
    {
        public string CompanyType { get; set; }

        public string RegistrationNumber { get; set; }

        public static PersonInformationResultLegalPerson Create(PersonInformationResponse personInformation)
        {
            if (personInformation == null) return null;

            return new PersonInformationResultLegalPerson
            {
                Address = personInformation.Address,
                Contacts = GetContactResult(personInformation.Contacts),
                HasBlockedContract = personInformation.HasBlockedContract,
                Name = personInformation.Name,
                NationalCode = personInformation.NationalCode,
                CompanyType=personInformation.CompanyType,
                RegistrationNumber = personInformation.RegistrationNumber
            };
        }

    }

    #endregion
}

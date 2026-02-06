using System.Collections.Generic;
using System.Linq;

namespace Test.Unit.Mediators.IranianRanking.GetBasicReport.Models.SubModels
{
    #region RESPONSE

    public class PersonInformationResponseTest
    {
        public string Name { get; set; }
        public string NationalCode { get; set; }
        public string Address { get; set; }
        public List<ContactResponseTest> Contacts { get; set; }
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
    public class PersonInformationResultTest
    {
        public string Name { get; set; }
        public string NationalCode { get; set; }
        public string Address { get; set; }
        public List<ContactResultTest> Contacts { get; set; }
        public bool? HasBlockedContract { get; set; }

        public static List<ContactResultTest> GetContactResult(List<ContactResponseTest> contacts)
        {
            var contactResults = new List<ContactResultTest>();
            if (contacts != null && contacts.Any())
            {
                contacts.ForEach(x =>
                {
                    contactResults.Add(ContactResultTest.Create(x));
                }
               );
            }
            else
                contactResults = null;
            return contactResults;
        }

    }
    public class PersonInformationResultRealPersonTest : PersonInformationResultTest
    {
        public string DateOfBirth { get; set; }
        public string Family { get; set; }
        public string FatherName { get; set; }
        public string MaritalStatus { get; set; }
        public string PlaceOfBirth { get; set; }
        public string Sex { get; set; }

        internal static PersonInformationResultRealPersonTest Create(PersonInformationResponseTest personInformation)
        {
            if (personInformation == null) return null;

            return new PersonInformationResultRealPersonTest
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
    public class PersonInformationResultLegalPersonTest : PersonInformationResultTest
    {
        public string CompanyType { get; set; }
        public string RegistrationNumber { get; set; }

        internal static PersonInformationResultLegalPersonTest Create(PersonInformationResponseTest personInformation)
        {
            if (personInformation == null) return null;

            return new PersonInformationResultLegalPersonTest
            {
                Address = personInformation.Address,
                Contacts = GetContactResult(personInformation.Contacts),
                HasBlockedContract = personInformation.HasBlockedContract,
                Name = personInformation.Name,
                NationalCode = personInformation.NationalCode,
                CompanyType = personInformation.CompanyType,
                RegistrationNumber = personInformation.RegistrationNumber
            };
        }

    }

    #endregion
}

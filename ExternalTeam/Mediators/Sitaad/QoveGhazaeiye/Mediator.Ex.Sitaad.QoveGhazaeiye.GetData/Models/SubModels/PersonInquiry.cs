

using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.QoveGhazaeiye.GetData.Models.SubModels
{
    #region Response
    public class PersonInquiry
    {
        [JsonProperty("NationalNo")]
        public string NationalNumber { get; set; }

        [JsonProperty("Birthdate")]
        public string BirthDate { get; set; }

        [JsonProperty("Name")]
        public string Name { get; set; }

        [JsonProperty("Family")]
        public string Family { get; set; }

        [JsonProperty("AgentType")]
        public string AgentType { get; set; }

        [JsonProperty("PersonType")]
        public string PersonType { get; set; }

        [JsonProperty("PersonType_code")]
        public string PersonTypeCode { get; set; }

        [JsonProperty("NationalNoMovakel")]
        public string MovakelNationalNumber { get; set; }

        [JsonProperty("NameMovakel")]
        public string MovakelName { get; set; }

        [JsonProperty("FamilyMovakel")]
        public string MovakelFamily { get; set; }

        [JsonProperty("txtRelation")]
        public string TxtRelation { get; set; }

        [JsonProperty("RoleType")]
        public string RoleType { get; set; }

        [JsonProperty("Person_RoleType_code")]
        public string PersonRoleTypeCode { get; set; }

    }
    #endregion

    #region Result
    public class PersonInquiryResult
    {
        public string NationalNumber { get; set; }

        public string BirthDate { get; set; }

        public string Name { get; set; }

        public string Family { get; set; }

        public string AgentType { get; set; }

        public string PersonType { get; set; }

        public string PersonTypeCode { get; set; }

        public string MovakelNationalNumber { get; set; }

        public string MovakelName { get; set; }

        public string MovakelFamily { get; set; }

        public string TxtRelation { get; set; }

        public string RoleType { get; set; }

        public string PersonRoleTypeCode { get; set; }

        public static PersonInquiryResult Create(PersonInquiry person)
        {
            if (person is null)
                return null;
            return new PersonInquiryResult
            {
                NationalNumber = person.NationalNumber,
                Name = person.Name,
                Family = person.Family,
                RoleType = person.RoleType,
                AgentType = person.AgentType,   
                BirthDate = person.BirthDate,
                PersonType = person.PersonType,
                MovakelName = person.MovakelName,
                TxtRelation = person.TxtRelation,
                MovakelFamily = person.MovakelFamily,
                PersonTypeCode = person.PersonTypeCode,
                PersonRoleTypeCode = person.PersonRoleTypeCode,
                MovakelNationalNumber = person.MovakelNationalNumber,
                
            };
        }
    }
    #endregion
}

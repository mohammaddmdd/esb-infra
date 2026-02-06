using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Samt.BaseLicenseInquiry.Models.SubModels
{
    public class User
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("first_name")]
        public string FirstName { get; set; }

        [JsonProperty("last_name")]
        public string LastName { get; set; }

        [JsonProperty("national_id")]
        public string NationalId { get; set; }

        [JsonProperty("mobile")]
        public string Mobile { get; set; }

        [JsonProperty("birth_date")]
        public string BirthDate { get; set; }

        [JsonProperty("father_name")]
        public string FatherName { get; set; }

        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("religion")]
        public long? Religion { get; set; }

        [JsonProperty("military_status")]
        public string MilitaryStatus { get; set; }

        [JsonProperty("military_status_int")]
        public long? MilitaryStatusInt { get; set; }

        [JsonProperty("identity_number")]
        public string IdentityNumber { get; set; }

        [JsonProperty("is_household")]
        public bool? IsHouseHold { get; set; }

        [JsonProperty("is_married")]
        public bool? IsMarried { get; set; }

        [JsonProperty("is_foreigner")]
        public bool? IsForeigner { get; set; }

        [JsonProperty("person_type_int")]
        public long? PersonTypeInt { get; set; }

        [JsonProperty("edu_degree")]
        public long? EducationDegree { get; set; }
    }

    public class UserResult
    {
        public long? Id { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string NationalId { get; set; }

        public string Mobile { get; set; }

        public string BirthDate { get; set; }

        public string FatherName { get; set; }

        public string Gender { get; set; }

        public long? Religion { get; set; }

        public string MilitaryStatus { get; set; }

        public long? MilitaryStatusInt { get; set; }

        public string IdentityNumber { get; set; }

        public bool? IsHouseHold { get; set; }

        public bool? IsMarried { get; set; }

        public bool? IsForeigner { get; set; }

        public long? PersonTypeInt { get; set; }

        public long? EducationDegree { get; set; }

        public static UserResult Create(User user)
        {
            if (user is null)
                return null;

            return new UserResult
            {
                Id = user.Id,
                Mobile = user.Mobile,
                Gender = user.Gender,
                LastName = user.LastName,
                Religion = user.Religion,
                IsMarried = user.IsMarried,
                BirthDate = user.BirthDate,
                FirstName = user.FirstName,
                NationalId = user.NationalId,
                FatherName = user.FatherName,
                IsHouseHold = user.IsHouseHold,
                IsForeigner = user.IsForeigner,
                PersonTypeInt = user.PersonTypeInt,
                MilitaryStatus = user.MilitaryStatus,
                IdentityNumber = user.IdentityNumber,
                EducationDegree = user.EducationDegree,
                MilitaryStatusInt = user.MilitaryStatusInt,
            };
        }
    }
}

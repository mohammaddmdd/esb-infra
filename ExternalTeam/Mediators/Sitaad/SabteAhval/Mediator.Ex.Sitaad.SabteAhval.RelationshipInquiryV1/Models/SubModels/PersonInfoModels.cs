using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Models.SubModels
{
    public class PersonInfoResponse
    {
        [JsonProperty("personNin")]
        public long? PersonNin { get; set; }

        [JsonProperty("relationType")]
        public string RelationType { get; set; }
    }

    public class PersonInfoResult
    {
        public long? PersonNin { get; set; }

        public string RelationType { get; set; }

        public static PersonInfoResult Set(PersonInfoResponse personInfo)
        {
            if (personInfo is null)
                return null;

            return new PersonInfoResult
            {

                PersonNin = personInfo.PersonNin,
                RelationType = personInfo.RelationType
            };
        }
    }
}

using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetStandardReport.Models.SubModels
{
    #region Response
    public class PersonRoleResponse
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("numberOfContracts")]
        public long? NumberOfContracts { get; set; }

        //[JsonProperty("code")]
        //public string Code { get; set; }
    }
    #endregion

    #region Result
    public class PersonRoleResult
    {
        public string Title { get; set; }
        public long? NumberOfContracts { get; set; }

        public static PersonRoleResult Set(PersonRoleResponse personRoleResponse)
        {
            if (personRoleResponse is null)
                return null;

            return new PersonRoleResult()
            {
                NumberOfContracts = personRoleResponse.NumberOfContracts,
                Title = personRoleResponse.Title
            };
        }
    }
    #endregion
}

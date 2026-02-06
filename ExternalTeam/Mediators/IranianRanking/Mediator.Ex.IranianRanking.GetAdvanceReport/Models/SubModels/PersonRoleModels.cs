using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetAdvanceReport.Models.SubModels
{
    #region Response

    public class PersonRoleResponse
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("numberOfContracts")]
        public long? NumberOfContracts { get; set; }        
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
                Title = personRoleResponse.Title,
                NumberOfContracts = personRoleResponse.NumberOfContracts
            };
        }
    }

    #endregion
}

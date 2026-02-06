using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetStandardReport.Models.SubModels
{
    #region Response
    public class PersonNegativeStatusResponse
    {
        [JsonProperty("organizationName")]
        public string OrganizationName { get; set; }

        [JsonProperty("organizationType")]
        public string OrganizationType { get; set; }

        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }
    }
    #endregion

    #region Result
    public class PersonNegativeStatusResult
    {
        public string OrganizationName { get; set; }
        public string OrganizationType { get; set; }
        public string Date { get; set; }
        public string State { get; set; }

        public static PersonNegativeStatusResult Set(PersonNegativeStatusResponse personNegativeStatusResponse)
        {
            if (personNegativeStatusResponse is null)
                return null;

            return new PersonNegativeStatusResult()
            {
                Date = personNegativeStatusResponse.Date,
                OrganizationName = personNegativeStatusResponse.OrganizationName,
                OrganizationType = personNegativeStatusResponse.OrganizationType,
                State = personNegativeStatusResponse.State
            };
        }
    }
    #endregion
}

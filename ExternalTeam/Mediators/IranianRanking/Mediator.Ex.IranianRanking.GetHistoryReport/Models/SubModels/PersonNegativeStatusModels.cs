using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetHistoryReport.Models.SubModels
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

        public static PersonNegativeStatusResult Set(PersonNegativeStatusResponse response)
        {
            if (response is null) return null;

            return new PersonNegativeStatusResult
            {
                OrganizationName = response.OrganizationName,
                OrganizationType = response.OrganizationType,
                Date = response.Date,
                State = response.State               
            };
        }
    }

    #endregion
}

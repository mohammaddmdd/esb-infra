using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetHistoryReport.Models.SubModels
{
    #region Response

    public class HistoryResponse
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("mainHistoryType")]
        public string MainHistoryType { get; set; }

        [JsonProperty("subHistoryType")]
        public string SubHistoryType { get; set; }

        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("organizationName")]
        public string OrganizationName { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }        
    }

    #endregion

    #region Result
    
    public class HistoryResult
    {
        public string Name { get; set; }

        public string MainHistoryType { get; set; }

        public string SubHistoryType { get; set; }

        public string Date { get; set; }

        public string OrganizationName { get; set; }

        public string Description { get; set; }

        public static HistoryResult Set(HistoryResponse response)
        {
            if (response is null) return null;

            return new HistoryResult
            {
                Date = response.Date,
                Description = response.Description,
                MainHistoryType = response.MainHistoryType,
                Name = response.Name,
                OrganizationName = response.OrganizationName,
                SubHistoryType = response.SubHistoryType                
            };
        }
    }
    #endregion
}

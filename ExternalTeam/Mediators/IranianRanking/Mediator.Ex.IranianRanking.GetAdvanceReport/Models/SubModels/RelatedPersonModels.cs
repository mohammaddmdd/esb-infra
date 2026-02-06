using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetAdvanceReport.Models.SubModels
{
    #region Response
    public class RelatedPersonResponse
    {
        [JsonProperty("customerRole")]
        public string CustomerRole { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }
    }
    #endregion

    #region Result
    public class RelatedPersonResult
    {
        public string CustomerRole { get; set; }
        public string NationalCode { get; set; }

        public static RelatedPersonResult Set(RelatedPersonResponse relatedPersonResponse)
        {
            if (relatedPersonResponse is null)
                return null;

            return new RelatedPersonResult()
            {
                CustomerRole = relatedPersonResponse.CustomerRole,
                NationalCode = relatedPersonResponse.NationalCode
            };
        }
    }
    #endregion    
}

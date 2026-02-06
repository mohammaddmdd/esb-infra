using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetCreditScoreCalcReport.Models.SubModels
{
    #region Response

    public class ContactResponse
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }
    }

    #endregion

    #region Result

    public class ContactResult
    {
        public string Title { get; set; }
        public string Value { get; set; }

        public static ContactResult Set(ContactResponse contactResponse)
        {
            if (contactResponse is null)
                return null;

            return new ContactResult()
            {
                Title = contactResponse.Title,
                Value = contactResponse.Value
            };
        }
    }

    #endregion
}

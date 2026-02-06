using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetCreditScoreReport.Models.SubModels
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

        public static ContactResult Set(ContactResponse contact)
        { 
            if(contact is null) return null;

            return new ContactResult
            { 
                Title = contact.Title,
                Value = contact.Value
            };
        }
    }

    #endregion
}

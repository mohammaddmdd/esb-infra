using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Stamp.ReservedStampInquiry.Models.SubModels
{
    public class ErrorMessageResponse
    {
        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("code")]
        public long? Code { get; set; }
    }

    public class ErrorMessageResult
    {        
        public string Description { get; set; }
        
        public long? Code { get; set; }

        public static ErrorMessageResult Set(ErrorMessageResponse response)
        {
            if(response is null)
                return null;

            return new ErrorMessageResult
            {
                Description = response.Description,
                Code = response.Code,
            };
        }
    }
}

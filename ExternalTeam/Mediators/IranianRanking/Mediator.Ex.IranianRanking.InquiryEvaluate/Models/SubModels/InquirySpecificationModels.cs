
using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.InquiryEvaluate.Models.SubModels
{
    #region Response 

    public class InquirySpecificationResponse
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("score")]
        public decimal? Score { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("colorCode")]
        public string ColorCode { get; set; }
    }

    #endregion

    #region Result

    public class InquirySpecificationResult
    {
        public string Title { get; set; }

        public decimal? Score { get; set; }
        public string Description { get; set; }
        public string ColorCode { get; set; }

        public static InquirySpecificationResult Set(InquirySpecificationResponse InquirySpecification)
        { 
            if(InquirySpecification is null) return null;

            return new InquirySpecificationResult
            {
                Title = InquirySpecification.Title,
                Score = InquirySpecification.Score,
                Description = InquirySpecification.Description,
                ColorCode = InquirySpecification.ColorCode,
            };
        }
    }

    #endregion
}

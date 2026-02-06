using Mediator.Dgt.Pod.Podium.InquiryFaceVerification.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.InquiryFaceVerification.Models.ResultModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.InquiryFaceVerification.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultInquiryMatchResult InquiryMatchResult { get; set; }

        public static ResultData Create(Response response, ResponseStatusInformation statusInformationData, ResponseAiResult aiResult)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                InquiryMatchResult = ResultInquiryMatchResult.Create(statusInformationData, aiResult)
            };
        }
    }
}

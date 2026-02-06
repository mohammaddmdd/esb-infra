using Mediator.Dgt.Pod.Podium.InquiryFaceVerification.Helpers;
using Mediator.Dgt.Pod.Podium.InquiryFaceVerification.Models.ResponseModels;

namespace Mediator.Dgt.Pod.Podium.InquiryFaceVerification.Models.ResultModels
{
    public class ResultInquiryMatchResult
    {
        public long? RequestStatusCode { get; set; }

        public string RequestStatusText { get; set; }

        public long? Confidence { get; set; }

        public long? VerifyStatus { get; set; }

        public bool? IsLive { get; set; }

        public long? LiveConfidence { get; set; }

        public string ComparisonState { get; set; }

        public string Reason { get; set; }

        public string RequestTime { get; set; }

        public string ResponseTime { get; set; }

        public long? RetryCount { get; set; }

        public string Tracker { get; set; }

        public string ImageUrl { get; set; }

        public string VideoUrl { get; set; }

        public bool? ImageContentUse { get; set; }

        public string CallbackTracker { get; set; }

        public static ResultInquiryMatchResult Create(ResponseStatusInformation statusInformationData, ResponseAiResult aiResult)
        {
            if (statusInformationData == null)
                return null;

            var confidenceStatusData = aiResult?.Response;

            return new ResultInquiryMatchResult()
            {
                RequestStatusCode = statusInformationData.RequestStatusCode,
                RequestStatusText = statusInformationData.RequestStatusText,
                Confidence = confidenceStatusData?.Confidence,
                IsLive = confidenceStatusData?.IsLive,
                LiveConfidence = confidenceStatusData?.LiveConfidence.ConvertStringToLong(),
                VerifyStatus = confidenceStatusData?.VerifyStatus,
                ComparisonState = statusInformationData.ComparisonState,
                ImageContentUse = aiResult?.ImageContentUse,
                ImageUrl = aiResult?.ImageUrl,
                Reason = statusInformationData.Reason,
                RequestTime = statusInformationData.RequestTime,
                ResponseTime = statusInformationData.ResponseTime,
                RetryCount = statusInformationData.RetryCount,
                Tracker = statusInformationData.Tracker,
                VideoUrl = aiResult?.VideoUrl,
                CallbackTracker = aiResult?.CallbackTracker
            };
        }

    }
}

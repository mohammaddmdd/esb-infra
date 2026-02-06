
namespace Mediator.Ex.Chakad.ChallengeCode.Models.SubModels
{
    public class ResultData
    {
        public string RequestTraceId { get; set; }
                
        internal static ResultData Create(string requestTrcaeId)
        {
            return new ResultData
            {
                RequestTraceId = requestTrcaeId,
            };
        }
    }

    public class SuccessResultData : ResultData
    {
        public string ChallengeCode { get; set; }

        public string ActivationTicketId { get; set; }

        internal static SuccessResultData Create(Response response, string requestTrcaeId)
        {
            if (response == null)
                return null;

            return new SuccessResultData
            {
                RequestTraceId = requestTrcaeId,
                ChallengeCode = response.ChallengeCode,
                ActivationTicketId = response.ActivationTicketId
            };
        }
    }
}

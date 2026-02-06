
namespace Test.Unit.Mediators.Cbi.Chakad.ChallengeCode.Models.SubTestModels
{
    public class ResultDataTest
    {
        public string RequestTraceId { get; set; }

        internal static ResultDataTest Create(string requestTrcaeId)
        {
            return new ResultDataTest
            {
                RequestTraceId = requestTrcaeId,
            };
        }
    }

    public class SuccessResultDataTest : ResultDataTest
    {
        public string ChallengeCode { get; set; }

        public string ActivationTicketId { get; set; }

        internal static SuccessResultDataTest Create(ResponseTest response, string requestTrcaeId)
        {
            if (response == null)
                return null;

            return new SuccessResultDataTest
            {
                RequestTraceId = requestTrcaeId,
                ChallengeCode = response.ChallengeCode,
                ActivationTicketId = response.ActivationTicketId
            };
        }

        internal static ResultDataTest Set(string requestTrcaeId)
        {
            return new ResultDataTest
            {
                RequestTraceId = requestTrcaeId,
            };
        }
    }
}

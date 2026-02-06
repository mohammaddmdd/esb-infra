using Mediator.Dgt.Pod.SSO.UpdateRateLimit.Models.ResultModels;

namespace Mediator.Dgt.Pod.Sso.UpdateRateLimit.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public long? Credit { get; set; }

        public long? CreditInterval { get; set; }

        public string TimeUnit { get; set; }

        public ResultUser User { get; set; }

        public static ResultData Create(Response response,string referenceNumber)
        {
            if (response is null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = referenceNumber,
                Credit = response.Credit,
                CreditInterval = response.CreditInterval,
                TimeUnit = response.TimeUnit,
                User = ResultUser.Create(response.User)
            };
        }
    }
}
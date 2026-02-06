using Mediator.Dgt.Pod.SSO.AddRateLimit.Models.ResultModels;

namespace Mediator.Dgt.Pod.SSO.AddRateLimit.Models
{
    public class ResultData
    {
        public long? Credit { get; set; }

        public long? CreditInterval { get; set; }

        public string TimeUnit { get; set; }

        public string ReferenceNumber { get; set; }

        public ResultUser User { get; set; }

        public static ResultData Create(Response response, string referenceNumber)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                Credit = response.Credit,
                CreditInterval = response.CreditInterval,
                TimeUnit = response.TimeUnit,
                ReferenceNumber = referenceNumber,
                User = ResultUser.Create(response.User)
            };
        }
    }
}
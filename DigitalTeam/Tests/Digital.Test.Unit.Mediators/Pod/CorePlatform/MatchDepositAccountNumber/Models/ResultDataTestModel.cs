using Digital.Test.Unit.Mediators.Pod.CorePlatform.MatchDepositAccountNumber.Models.ResultModels;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.MatchDepositAccountNumber.Models
{
    public class ResultDataTest
    {
        public ResultMatchedDeposit Result { get; set; }

        public long? TotalCount { get; set; }

        public string ReferenceNumber { get; set; }

        public string Ott { get; set; }

        public static ResultDataTest Create(ResponseTest response)
        {
            if (response == null)
                return null;

            return new ResultDataTest()
            {
                ReferenceNumber = response.ReferenceNumber,
                TotalCount = response.Count,
                Ott = response.Ott,
                Result = ResultMatchedDeposit.Create(response.Result)
            };
        }
    }
}
using Mediator.Dgt.Pod.CorePlatform.MatchDepositAccountNumber.Models.ResultModels;

namespace Mediator.Dgt.Pod.CorePlatform.MatchDepositAccountNumber.Models
{
    internal class ResultData
    {
        public ResultMatchedDeposit Result { get; set; }

        public long? TotalCount { get; set; }

        public string ReferenceNumber { get; set; }

        public string Ott { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                TotalCount = response.Count,
                Ott = response.Ott,
                Result = ResultMatchedDeposit.Create(response.Result)
            };
        }
    }
}
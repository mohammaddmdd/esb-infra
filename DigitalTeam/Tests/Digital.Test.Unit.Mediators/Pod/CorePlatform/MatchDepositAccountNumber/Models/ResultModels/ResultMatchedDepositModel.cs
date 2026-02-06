using Digital.Test.Unit.Mediators.Pod.CorePlatform.MatchDepositAccountNumber.Models.ResponseModels;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.MatchDepositAccountNumber.Models.ResultModels
{
    public class ResultMatchedDeposit
    {
        public string NationalCode { get; set; }

        public string DepositAccountNumber { get; set; }

        public bool? Match { get; set; }

        public static ResultMatchedDeposit Create(ResponseMatchedDeposit data)
        {
            if (data == null)
                return null;

            return new ResultMatchedDeposit()
            {
                NationalCode = data.NationalCode,
                DepositAccountNumber = data.DepositAccountNumber,
                Match = data.Match
            };
        }
    }
}
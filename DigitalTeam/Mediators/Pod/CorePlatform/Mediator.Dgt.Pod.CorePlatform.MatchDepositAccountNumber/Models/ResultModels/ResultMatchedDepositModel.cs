using Mediator.Dgt.Pod.CorePlatform.MatchDepositAccountNumber.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.MatchDepositAccountNumber.Models.ResultModels
{
    internal class ResultMatchedDeposit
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
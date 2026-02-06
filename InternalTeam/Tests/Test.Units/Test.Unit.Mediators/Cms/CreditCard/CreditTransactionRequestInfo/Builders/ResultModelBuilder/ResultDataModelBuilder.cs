using Test.Unit.Mediators.Cms.CreditCard.CreditTransactionRequestInfo.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Cms.CreditCard.CreditTransactionRequestInfo.Builders.ResultModelBuilder
{
    public class ResultData
    {
        public string RsCode { get; set; }

        public string InputData { get; set; }

        public string Message { get; set; }

        public string CoreRSCode { get; set; }

        public string TransactionDate { get; set; }

        public string TransactionTime { get; set; }

        public string TransactionSequenceCounter { get; set; }

        public int? TrxRequestIfxType { get; set; }

        public string Amount { get; set; }

        public string BankId { get; set; }

        public string TerminalId { get; set; }

        public string CardPAN { get; set; }

        public static ResultData Create(Response response)
        {
            return new ResultData
            {
                TransactionDate = response.TransactionDate,
                TransactionTime = response.TransactionTime,
                TransactionSequenceCounter = response.TransactionSequenceCounter,
                TrxRequestIfxType = response.TrxRequestIfxType,
                Amount = response.Amount,
                BankId = response.BankId,
                TerminalId = response.TerminalId,
                CardPAN = response.CardPan,
            };
        }
    }
}

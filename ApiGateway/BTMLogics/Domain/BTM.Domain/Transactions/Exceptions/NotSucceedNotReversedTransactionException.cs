using ServiceBus.ApiGateway.Core.Business.Enums;

namespace BTM.Domain.Transactions.Exceptions
{
    public class NotSucceedNotReversedTransactionException : TransacionException
    {
        private readonly string _customMessage;
        public override string Message => _customMessage;

        public NotSucceedNotReversedTransactionException(TransactionState? tranState) : base(0, string.Empty)
        {
            (Code, _customMessage) = GetResultMessageByTrxState(tranState);
        }

        private (int RsCode, string faMessage) GetResultMessageByTrxState(TransactionState? tranState)
        {
            switch (tranState)
            {
                case TransactionState.InProgress: return (1975, "تراکنش قبلی در حال انجام است");
                case TransactionState.Success: return (1735, "تراکنش قبلا انجام شده و موفقيت آميز بوده است");
                case TransactionState.Failed: return (1979, "تراکنش قبلا انجام شده و نا موفق بوده است");
                case TransactionState.Reversing: return (1976, "تراکنش در حال بازگشت/اصلاحیه می باشد");
                case TransactionState.Reversed: return (1977, "تراکنش بازگشت/اصلاحیه با موفقیت انجام شده است");
                case TransactionState.Verified: return (1983, "تراکنش قبلا باموفقیت انجام و تایید شده است");
                case TransactionState.Unkown:
                case null:
                default: return (1978, "وضعیت تراکنش نا مشخص می باشد");
            }
        }
    }
}

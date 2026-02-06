using BTM.Domain.Transactions;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions.DTOs;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using SharedLibrary_Temp;

namespace ServiceBus.ApiGateway.BTS.ApplicationService.Transactions.Helpers
{
    public static class GetOrInserResultDTOExtractor
    {
        public static GetOrInserResultDTO Extract(string persianDate, Transaction transaction, int defaultRsCode = 0, bool? isOriginalTrx = true)
        {
            if (transaction == null)
                return null;

            var startDate = PersianDateTimeHelper.ParseShort(persianDate).ToDateTime();
            var trxExtraPartStartIndex = transaction.ReusedCount > 0 ? (transaction.TransactionKindStep?.SplitString(",")?.Length ?? 1) * transaction.ReusedCount : 0;

            return new GetOrInserResultDTO(transaction, trxExtraPartStartIndex, isOriginalTrx, defaultRsCode, startDate);

        }

        private static (int RsCode, string faMessage) GetResultMessageByTrxState(TransactionState? tranState)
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

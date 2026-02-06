using System;
using ServiceBus.ApiGateway.Core.Business.Enums;
using BTM.Domain.Transactions;

namespace ServiceBus.ApiGateway.BTS.Contracts.Transactions.DTOs
{

    public class GetOrInserResultDTO
    {
        public string TransactionId { get; private set; }
        public string RequestId { get; private set; }
        public int ClientId { get; private set; }
        public string Body { get; private set; }
        public string ReqBody { get; private set; }
        public TransactionState? State { get; private set; }
        public DateTime InsertDate { get; private set; }
        public DateTime? UpdatedDateTime { get; private set; }
        public DateTime? RequestDateTime { get; private set; }
        public int? RsCode { get; private set; }
        public string TransactionKindStep { get; private set; }
        public string TransactionKindReversed { get; private set; }
        public int ReusedCount { get; private set; }
        public bool? IsOriginalTransaction { get; private set; } = true;
        public int TrxExtraPartStartIndex { get; private set; }
        public string UserClaim { get; private set; }
        public bool Reversible { get; private set; }
        public bool ReversibleByClient { get; private set; }
        public GetOrInserResultDTO(Transaction transaction, int trxExtraPartStartIndex, bool? isOriginalTrx, int defaultRsCode, DateTime startDate)
        {
            TransactionId = transaction.TransactionId;
            RequestId = transaction.RequestId;
            ClientId = transaction.ClientId;
            State = (TransactionState)transaction.State;
            RsCode = defaultRsCode > 0 ? defaultRsCode : transaction.InsertDate >= startDate ? GetResultMessageByTrxState(transaction.State).RsCode : 1056;
            Body = transaction.ResponseBody;
            ReqBody = transaction.RequestBody;
            UpdatedDateTime = transaction.UpdatedDateTime;
            InsertDate = transaction.InsertDate;
            RequestDateTime = transaction.RequestDateTime;
            TransactionKindReversed = transaction.TransactionKindReversed;
            TransactionKindStep = transaction.TransactionKindStep;
            ReusedCount = transaction.ReusedCount;
            IsOriginalTransaction = isOriginalTrx;
            TrxExtraPartStartIndex = trxExtraPartStartIndex;
            UserClaim = transaction.UserClaim;
            Reversible = !transaction.Irreversible;
			ReversibleByClient = !transaction.IrReversibleByClient.GetValueOrDefault(false);
        }

        public GetOrInserResultDTO(Transaction transaction)
        {
            TransactionId = transaction.TransactionId;
            RequestId = transaction.RequestId;
            ClientId = transaction.ClientId;
            State = transaction.State == null ? State : (TransactionState)transaction.State;
            RsCode = transaction.EsbResponseRsCode;
            Body = transaction.ResponseBody;
            ReqBody = transaction.RequestBody;
            UpdatedDateTime = transaction.UpdatedDateTime;
            InsertDate = transaction.InsertDate;
            RequestDateTime = transaction.RequestDateTime;
            TransactionKindReversed = transaction.TransactionKindReversed;
            TransactionKindStep = transaction.TransactionKindStep;
            ReusedCount = transaction.ReusedCount;
            UserClaim = transaction.UserClaim;
            Reversible = !transaction.Irreversible;
			ReversibleByClient = !transaction.IrReversibleByClient.GetValueOrDefault(false);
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
        //public static TransactionSmallViewModel Set(TransactionSmallInsertOrUpdateModel model)
        //{
        //    if (model == null)
        //        return null;
        //    return new TransactionSmallViewModel
        //    {
        //        TransactionId = model.TransactionId,
        //        RequestId = model.RequestId,
        //        ClientId = model.ClientId,
        //        State = model.State,
        //        RsCode = 1,
        //        InsertDate = model.InsertDate
        //    };
        //}

        //public static TransactionSmallViewModel SetFailed(TransactionSmallInsertOrUpdateModel model, int rsCode)
        //{
        //    if (model == null)
        //        return null;
        //    return new TransactionSmallViewModel
        //    {
        //        TransactionId = model.TransactionId,
        //        RequestId = model.RequestId,
        //        ClientId = model.ClientId,
        //        State = TransactionState.Unkown,
        //        RsCode = rsCode,
        //        InsertDate = model.InsertDate
        //    };
        //}
    }
}

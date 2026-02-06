using Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Helpers;
using Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Models.ResultModels
{
    public class ResultBlockInfo
    {

        public long? Id { get; set; }

        public ResultCurrency Currency { get; set; }

        public string Status { get; set; }

        public string Type { get; set; }

        public decimal? Amount { get; set; }

        public string CreationDate { get; set; }

        public ResultIssuer Issuer { get; set; }

        public string SourceWallet { get; set; }

        public decimal? UnBlockAmount { get; set; }

        public string Description { get; set; }

        public string TransactionId { get; set; }

        public List<ResultUnBlockInfo> UnBlockInfoList { get; set; }

        public ResultBlockedUser BlockedUser { get; set; }

        public decimal? WillBeBlockAmount { get; set; }

        public ResultWallet Wallet { get; set; }

        public string BlockEndDate { get; set; }

        public string CauseType { get; set; }

        public bool? SendSmsForConfirm { get; set; }

        public string CancelDate { get; set; }

        public static ResultBlockInfo Create(ResponseBlockInfo data, ILogger logger)
        {
            if (data == null)
                return null;

            var result = new ResultBlockInfo()
            {
                Id = data.Id,
                Amount = data.Amount,
                BlockEndDate = data.BlockEndDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger).ToPersianDate(),
                CancelDate = data.CancelDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger).ToPersianDate(),
                CauseType = data.CauseType,
                CreationDate = data.CreationDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger).ToPersianDate(),
                Description = data.Description,
                SendSmsForConfirm = data.SendSmsForConfirm,
                SourceWallet = data.SourceWallet,
                Status = data.Status,
                Type = data.Type,
                UnBlockAmount = data.UnBlockAmount,
                WillBeBlockAmount = data.WillBeBlockAmount,
                BlockedUser = ResultBlockedUser.Create(data.BlockedUser),
                Issuer = ResultIssuer.Create(data.Issuer),
                Wallet = ResultWallet.Create(data.Wallet),
                Currency = ResultCurrency.Create(data.Currency),
                TransactionId = data.UniqueId,
                UnBlockInfoList = data.UnBlockInfos?.Select(x => ResultUnBlockInfo.Create(x, logger)).ToList()
            };

            return result;
        }
    }
}

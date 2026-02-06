using Mediator.Dgt.Pod.CorePlatform.BlockCredit.Helpers;
using Mediator.Dgt.Pod.CorePlatform.BlockCredit.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.BlockCredit.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.BlockCredit.Models.ResultModels
{
    public class ResultBlockInfoServer
    {

        public long? Id { get; set; }

        public ResultCurrency Currency { get; set; }

        public string Status { get; set; }

        public string Type { get; set; }

        public decimal? Amount { get; set; }

        public string CreationDate { get; set; }

        public ResultUserServer Issuer { get; set; }

        public string SourceWallet { get; set; }

        public ResultGuildCode SourceGuildCode { get; set; }

        public decimal? UnblockAmount { get; set; }

        public string Description { get; set; }

        public string UniqueId { get; set; }

        public ResultUserServer BlockedUser { get; set; }

        public ResultLetterServer LetterInfo { get; set; }

        public decimal? WillBeBlockAmount { get; set; }

        public Resultwallet Wallet { get; set; }

        public string BlockEndDate { get; set; }

        public string CauseType { get; set; }

        public string PaymentNumber { get; set; }

        public string PaymentToolType { get; set; }

        public string PaymentLink { get; set; }

        public bool? SendSmsForConfirm { get; set; }

        public string CancelDate { get; set; }

        public List<ResultUnblockInfoServer> UnblockInfos { get; set; }

        public ResultBlockInfoMetadataServer Metadata { get; set; }


        public static ResultBlockInfoServer Create(ResponseBlockInfoServer data, ILogger logger)
        {
            if (data == null)
                return null;


            var result = new ResultBlockInfoServer()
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
                UnblockAmount = data.UnblockAmount,
                WillBeBlockAmount = data.WillBeBlockAmount,
                BlockedUser = ResultUserServer.Create(data.BlockedUser),
                Issuer = ResultUserServer.Create(data.Issuer),
                Wallet = Resultwallet.Create(data.Wallet),
                Currency = ResultCurrency.Create(data.Currency),
                UniqueId = data.UniqueId,
                LetterInfo = ResultLetterServer.Create(data.LetterInfo, logger),
                Metadata = ResultBlockInfoMetadataServer.Create(data.Metadata),
                PaymentLink = data.PaymentLink,
                PaymentNumber = data.PaymentNumber,
                PaymentToolType = data.PaymentToolType,
                UnblockInfos = data.UnblockInfoSrvList?.Select(x => ResultUnblockInfoServer.Create(x, logger)).ToList(),
                SourceGuildCode = ResultGuildCode.Create(data.SourceGuild, logger)


            };


            return result;
        }


    }
}

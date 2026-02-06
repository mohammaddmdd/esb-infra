using Mediator.Dgt.Pod.CorePlatform.CreateMultiDigitalAccount.Helpers;
using Mediator.Dgt.Pod.CorePlatform.CreateMultiDigitalAccount.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.CreateMultiDigitalAccount.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.CreateMultiDigitalAccount.Models.ResultModels
{
    public class ResultTransferToUser
    {
        public long? Id { get; set; }

        public decimal? Amount { get; set; }

        public string Date { get; set; }

        public ResultCurrency Currency { get; set; }

        public string Wallet { get; set; }

        public string Description { get; set; }

        public string UniqueId { get; set; }

        public string CauseType { get; set; }

        public string CauseId { get; set; }

        public string CreationDate { get; set; }

        public ResultUser DestUser { get; set; }

        public ResultUser SrcUser { get; set; }

        public ResultUser Caller { get; set; }

        public ResultCategoryElement DestGuild { get; set; }

        public static ResultTransferToUser Create(ResponseTransferToUser data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultTransferToUser()
            {
                Id = data.Id,
                Amount = data.Amount,
                Caller = ResultUser.Create(data.Caller),
                CauseId = data.CauseId,
                CauseType = data.CauseType,
                CreationDate = data.CreationDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                Currency = ResultCurrency.Create(data.Currency),
                Date = data.Date.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                Description = data.Description,
                DestGuild = ResultCategoryElement.Create(data.DestGuild),
                DestUser = ResultUser.Create(data.DestUser),
                SrcUser = ResultUser.Create(data.SrcUser),
                UniqueId = data.UniqueId,
                Wallet = data.Wallet
            };
        }
    }
}
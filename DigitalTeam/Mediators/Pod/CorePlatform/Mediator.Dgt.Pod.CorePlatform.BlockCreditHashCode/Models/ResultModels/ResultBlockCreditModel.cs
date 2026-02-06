using Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Helpers;
using Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Models.ResultModels
{
    public class ResultBlockCredit
    {

        public long? Id { get; set; }

        public List<long> BusinessIds { get; set; }

        public List<long> ProductIds { get; set; }

        public List<ResultGuildCode> GuildCodes { get; set; }

        public string HashCode { get; set; }

        public ResultUserServer User { get; set; }

        public ResultUserServer Creator { get; set; }

        public long? CreatorId { get; set; }

        public decimal? UsedAmount { get; set; }

        public decimal? RemainingAmount { get; set; }

        public string CreationDate { get; set; }

        public List<ResultBlockInfoServer> BlockInfos { get; set; }

        public string Username { get; set; }

        public string Name { get; set; }

        public string MaskedCellPhoneNumber { get; set; }

        public ResultUserServer Caller { get; set; }

        public bool? CanUseForCms { get; set; }

        public string PaymentTerminalType { get; set; }



        public static ResultBlockCredit Create(ResponseBlockCredit data, ILogger logger)
        {
            if (data == null)
                return null;

            var result = new ResultBlockCredit()
            {
                BusinessIds = data.BusinessIds,
                ProductIds = data.ProductIds,
                GuildCodes = data.GuildCodes?.Select(x => ResultGuildCode.Create(x, logger)).ToList(),
                CanUseForCms = data.CanUseForCms,
                CreationDate = data.CreationDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger).ToPersianDate(),
                CreatorId = data.CreatorId,
                Id = data.Id,
                MaskedCellPhoneNumber = data.MaskedCellPhoneNumber,
                RemainingAmount = data.RemainingAmount,
                HashCode = data.HashCode,
                UsedAmount = data.UsedAmount,
                Username = data.Username,
                BlockInfos = data.BlockInfos?.Select(x => ResultBlockInfoServer.Create(x, logger)).ToList(),
                Caller = ResultUserServer.Create(data.Caller),
                Creator = ResultUserServer.Create(data.Creator),
                User = ResultUserServer.Create(data.User),
                Name = data.Name,
                PaymentTerminalType = data.PaymentTerminalType


            };


            return result;
        }

    }
}

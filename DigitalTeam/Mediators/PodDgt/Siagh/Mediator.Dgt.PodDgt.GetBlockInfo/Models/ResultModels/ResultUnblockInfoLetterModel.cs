using Mediator.Dgt.PodDgt.GetBlockInfo.Helpers;
using Mediator.Dgt.PodDgt.GetBlockInfo.Models.ResponseModels;
using Mediator.Dgt.PodDgt.GetBlockInfo.Shared;
using Microsoft.Extensions.Logging;
namespace Mediator.Dgt.PodDgt.GetBlockInfo.Models.ResultModels
{
    public class ResultUnblockInfoLetter
    {
        public long? LetterIdentifier { get; set; }

        public string Title { get; set; }

        public string Number { get; set; }

        public string Date { get; set; }

        public string ReceiptDate { get; set; }

        public string Context { get; set; }

        public string CauseValue { get; set; }

        public string FileAddress { get; set; }

        public string Organization { get; set; }

        public static ResultUnblockInfoLetter Create(ResponseUnblockInfoLetterSrv data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultUnblockInfoLetter()
            {
                LetterIdentifier = data.Id,
                Title = data.Title,
                Number = data.Number,
                Date = data.LetterDate.ToSafeStringDateTimeWithoutDefault(logger, ConstVariables.ResultDateTimeFormat),
                ReceiptDate = data.ReceiptDate.ToSafeStringDateTimeWithoutDefault(logger, ConstVariables.ResultDateTimeFormat),
                Context = data.Description,
                CauseValue = data.Cause,
                FileAddress = data.FileAddress,
                Organization = data.Organization
            };
        }
    }
}

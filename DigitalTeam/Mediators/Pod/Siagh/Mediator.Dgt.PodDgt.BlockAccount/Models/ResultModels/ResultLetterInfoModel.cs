using Mediator.Dgt.PodDgt.BlockAccount.Helpers;
using Mediator.Dgt.PodDgt.BlockAccount.Models.ResponseModels;
using Mediator.Dgt.PodDgt.BlockAccount.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodDgt.BlockAccount.Models.ResultModels
{
    public class ResultLetterInfo
    {
        public long? LetterIdentifier { get; set; }

        public string Title { get; set; }

        public string Number { get; set; }

        public string Date { get; set; }

        public string ReceiptDate { get; set; }

        public string Context { get; set; }

        public string Organization { get; set; }

        public string CauseValue { get; set; }

        public string FileAddress { get; set; }

        public static ResultLetterInfo Create(ResponseLetterInfo data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultLetterInfo()
            {
                LetterIdentifier = data.Id,
                Title = data.Title,
                Number = data.Number,
                Date = data.LetterDate.ToSafeStringDateTimeWithoutDefault(logger, ConstVariables.ResultDateTimeFormat),
                ReceiptDate = data.ReceiptDate.ToSafeStringDateTimeWithoutDefault(logger, ConstVariables.ResultDateTimeFormat),
                Context = data.Description,
                CauseValue = data.Cause,
                Organization = data.Organization,
                FileAddress = data.FileAddress
            };
        }
    }
}

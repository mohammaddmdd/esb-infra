using Mediator.Dgt.Pod.CorePlatform.UnblockCustomerAccount.Helpers;
using Mediator.Dgt.Pod.CorePlatform.UnblockCustomerAccount.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.UnblockCustomerAccount.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.UnblockCustomerAccount.Models.ResultModels
{
    public class ResultUnblockInfoLetter
    {
        public long? Id { get; set; }

        public string Title { get; set; }

        public string Number { get; set; }

        public string Date { get; set; }

        public string ReceiptDate { get; set; }

        public string Context { get; set; }

        public string CauseValue { get; set; }

        public string FileAddress { get; set; }

        public string Organization { get; set; }

        public static ResultUnblockInfoLetter Create(ResponseUnblockInfoLetter data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultUnblockInfoLetter()
            {
                Id = data.Id,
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

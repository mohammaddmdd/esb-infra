using Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Helpers;
using Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Models.ResultModels
{
    public class ResultLetterServer
    {
        public long? Id { get; set; }

        public string Title { get; set; }

        public string Number { get; set; }

        public string LetterDate { get; set; }

        public string ReceiptDate { get; set; }

        public string Description { get; set; }

        public string Cause { get; set; }

        public string FileAddress { get; set; }

        public string Organization { get; set; }

        public static ResultLetterServer Create(ResponseLetterServer data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultLetterServer()
            {
                Id = data.Id,
                Cause = data.Cause,
                Description = data.Description,
                FileAddress = data.FileAddress,
                LetterDate = data.LetterDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger).ToPersianDate(),
                Number = data.Number,
                Organization = data.Organization,
                ReceiptDate = data.ReceiptDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger).ToPersianDate(),
                Title = data.Title


            };
        }

    }
}

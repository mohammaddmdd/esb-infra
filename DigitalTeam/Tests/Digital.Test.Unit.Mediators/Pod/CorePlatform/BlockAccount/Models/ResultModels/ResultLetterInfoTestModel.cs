using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Models.ResponseModels;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Shared;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Models.ResultModels
{
    public class ResultLetterInfoTest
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

        public static ResultLetterInfoTest Create(ResponseLetterInfoTest data)
        {
            if (data == null)
                return null;

            return new ResultLetterInfoTest()
            {
                LetterIdentifier = data.Id,
                Title = data.Title,
                Number = data.Number,
                Date = data.LetterDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
                ReceiptDate = data.ReceiptDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
                Context = data.Description,
                CauseValue = data.Cause,
                Organization = data.Organization,
                FileAddress = data.FileAddress
            };
        }
    }
}
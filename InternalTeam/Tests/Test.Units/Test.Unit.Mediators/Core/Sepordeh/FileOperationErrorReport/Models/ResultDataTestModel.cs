namespace Test.Unit.Mediators.Core.Sepordeh.FileOperationErrorReport.Models
{
    public class ResultDataTest
    {
        public string FileErrorContent { get; set; }

        public string StartDateTime { get; set; }

        public string FileStatus { get; set; }

        public string Identifier { get; set; }

        public static ResultDataTest Create(ResponseTest data)
        {
            if (data == null)
                return null;

            return new ResultDataTest()
            {
                Identifier = data.Identifier,
                FileErrorContent = data.FileErrorContent,
                FileStatus = data.FileStatus,
                StartDateTime = data.StartDateTime
            };
        }
    }
}

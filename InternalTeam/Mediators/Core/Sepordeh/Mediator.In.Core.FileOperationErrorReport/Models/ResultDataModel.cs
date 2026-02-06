namespace Mediator.In.Core.FileOperationErrorReport.Models
{
    internal class ResultData
    {
        public string FileErrorContent { get; set; }

        public string StartDateTime { get; set; }

        public string FileStatus { get; set; }

        public string Identifier { get; set; }

        public static ResultData Create(Response data)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                Identifier = data.Identifier,
                FileErrorContent = data.FileErrorContent,
                FileStatus = data.FileStatus,
                StartDateTime = data.StartDateTime
            };
        }
    }
}

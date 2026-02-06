namespace Test.Unit.Mediators.Core.Sepordeh.FileOperationSummaryReport.Models
{
    public class ResultDataTest
    {
        public string UseCaseName { get; set; }

        public string CreationDateAndTime { get; set; }

        public string UserFullName { get; set; }

        public string TodoTaskCount { get; set; }

        public string RunningTaskCount { get; set; }

        public string InQueueTaskCount { get; set; }

        public string CanceledTaskCount { get; set; }

        public string FailTaskCount { get; set; }

        public string DoneTaskCount { get; set; }

        public string TotalTaskCount { get; set; }

        public string FileStatus { get; set; }

        public static ResultDataTest Create(ResponseTest data)
        {
            if (data == null)
                return null;

            return new ResultDataTest()
            {
                CanceledTaskCount = data.CanceledTaskCount,
                CreationDateAndTime = data.CreationDateAndTime,
                DoneTaskCount = data.DoneTaskCount,
                TodoTaskCount = data.TodoTaskCount,
                FailTaskCount = data.FailTaskCount,
                FileStatus = data.FileStatus,
                InQueueTaskCount = data.InQueueTaskCount,
                RunningTaskCount = data.RunningTaskCount,
                TotalTaskCount = data.TotalTaskCount,
                UseCaseName = data.UseCaseName,
                UserFullName = data.UserFullName
            };
        }
    }
}
using ServiceBus.ApiGateway.BTM.JobBases;

namespace ServiceBus.ApiGateway.BTM.Notifications.Jobs
{
    public class AsyncReqOptions : IJobOptions
    {
        public bool JobEnabled { get; set; }
        public string JobName { get; set; }
        public string SymmetricKey { get; set; }
        public int Interval { get; set; }
        public int MaxTransactionsPerJob { get; set; }
        public int CareTime { get; set; }
        public int CareDate { get; set; } = 30;
        public int AsyncCareDate { get; set; } = 30;
        public int AsyncInprogressRetrySecond { get; set; } = 900;
        public int MaxDegreeOfParallelism { get; set; } = 5;
        public bool EnableAsyncNotif { get; set; } = false;
    }
}
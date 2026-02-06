using IBMProxy.JobBases;

namespace IBMProxy.Jobs.ESB
{
    public class ESBJobOptions : IJobOptions
    {
        public bool JobEnabled { get; set; }
        public string JobName { get; set; }
        public int MaximumCareTime { get; set; }
        public int IntervalCoefficient { get; set; }
        public int Interval { get; set; }
        public int DatabaseAdditionalDelayTime { get; set; }
        public DateTime StartTime {  get; set; }
		public int MaxTryCount { get; set; }
		public int MaxReversePerRunningJob { get; set; }
		public int DbCallTimeOut { get; set; }
        public int DbCallMaxRetryCount { get; set; }
        public int DbCallTakeRecordEachTime { get; set; }
	}
}
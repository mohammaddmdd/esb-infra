using IBMProxy.JobBases;

namespace IBMProxy.Jobs.Core
{
    public class CoreJobOptions : IJobOptions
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
	}
}
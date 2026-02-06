namespace IBMProxy.JobBases.SingleThreadProcessors
{
	public interface ISingleThreadProcessor<T> where T : IJobOptions
    {
        Task Process(object state);
        string JobName { get; }
    }
}
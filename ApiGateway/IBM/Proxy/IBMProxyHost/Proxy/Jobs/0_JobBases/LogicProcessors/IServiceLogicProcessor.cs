namespace IBMProxy.JobBases.LogicProcessors
{
	public interface IServiceLogicProcessor<T> where T : IJobOptions
    {
        Task Process(object state);
        void SetOptionData(T options);
        T GetOptions();
    }
}
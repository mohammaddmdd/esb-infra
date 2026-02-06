using System;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.JobBases.LogicProcessors
{
    public abstract class ServiceLogicProcessorTemplateMethod<T> : IServiceLogicProcessor<T> where T : IJobOptions
    {
        protected T _serviceOptions;

        public abstract Task Process(object state);

        public void SetOptionData(T options)
        {
            _serviceOptions = options ?? throw new NotSupportedException();
        }

        public T GetOptions()
        {
            return _serviceOptions;
        }
    }
}
using System;

namespace ServiceBus.ApiGateway.BTM.JobBases.Timer
{
    public interface ITimerRunner<T> where T : IJobOptions
    {
        void ConfigAndTriggerTimer(DateTime startTime, int interval);
        void Stop();
        void Dispose();
    }
}
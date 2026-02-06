using IBMProxy.JobBases.LogicProcessors;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog.Context;

namespace IBMProxy.JobBases.SingleThreadProcessors
{
	public abstract class SingleThreadProcessor<T> : ISingleThreadProcessor<T> where T : IJobOptions
    {
        public T ServiceOptions { get; set; }
        private int _executionCount;
        private bool _runningFlag;
        private readonly Semaphore RunningSemaphore = new Semaphore(1, 1);
        private readonly ILogger _logger;
        public IServiceProvider Services { get; }
        public string JobName { get; protected set; }

        protected SingleThreadProcessor(IServiceProvider services, ILogger logger)
        {
            _logger = logger;
            Services = services;
        }

        public async Task Process(object state)
        {

            using (LogContext.PushProperty("JobId", $"SingleThreadProcessor:{JobName},ExecutionCount:{_executionCount}"))
                try
                {

                    _logger.LogInformation($"Try to exec {JobName}.");

                    if (!_runningFlag)
                    {
                        RunningSemaphore.WaitOne();

                        if (_runningFlag)
                        {
                            RunningSemaphore.Release();
                            _logger.LogWarning($"AnotherJobIsRunning!? {JobName} JobIsInRunningState.");
                            return;
                        }

                        _runningFlag = true;
                        RunningSemaphore.Release();
                    }
                    else
                    {
                        _logger.LogWarning($"AnotherJobIsRunning!? {JobName} JobIsInRunningState.");
                        return;
                    }
                    _logger.LogInformation($"{JobName} is working. Total run: {Interlocked.Increment(ref _executionCount)}.");

                    using (var scope = Services.CreateScope())
                    {
                        var serviceLogicProcessor = scope.ServiceProvider.GetRequiredService<IServiceLogicProcessor<T>>();
                        serviceLogicProcessor.SetOptionData(ServiceOptions);

                        //if (serviceLogicProcessor.GetOptions().JobEnabled)
                            await serviceLogicProcessor.Process(state);
                        //else
                        //    _logger.LogInformation($"{JobName} is disabled.");
                    }


                    _logger.LogInformation($"{JobName} is finished.");
                    RunningSemaphore.WaitOne();
                    _runningFlag = false;
                    RunningSemaphore.Release();
                }
                catch (Exception ex)
                {
                    RunningSemaphore.WaitOne();
                    _runningFlag = false;
                    RunningSemaphore.Release();
                    _logger.LogError(ex, ex.Message);
                }
        }


    }
}
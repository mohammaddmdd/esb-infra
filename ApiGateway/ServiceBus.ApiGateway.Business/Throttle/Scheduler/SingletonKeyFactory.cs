//using Microsoft.Extensions.DependencyInjection;
//using Quartz;
//using Quartz.Spi;
//using System;
//
//namespace ServiceBus.ApiGateway.Business.Throttle.Scheduler
//{
//    public class SingletonKeyFactory : IJobFactory
//    {
//        private readonly IServiceProvider _serviceProvider;
//        public SingletonKeyFactory(IServiceProvider serviceProvider)
//        {
//            _serviceProvider = serviceProvider;
//        }
//        public IJob NewJob(TriggerFiredBundle bundle, IScheduler scheduler)
//        {
//            return _serviceProvider.GetRequiredService(bundle.JobDetail.JobType) as IJob;
//        }

//        public void ReturnJob(IJob job)
//        {
            
//        }
//    }
//}

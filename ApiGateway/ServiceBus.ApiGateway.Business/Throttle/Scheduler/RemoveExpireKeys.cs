//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Logging;
//using Quartz;
//using ServiceBus.ApiGateway.Business.Helper;
//using ServiceBus.ApiGateway.Core.Business.Mediator;
//using ServiceBus.ApiGateway.Core.Business.Options;
//using ServiceBus.ApiGateway.Core.Business.Throttle;
//using ServiceBus.ApiGateway.Infra.DataContext.EF;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;

// MOVED TO ESB PROJECT

//namespace ServiceBus.ApiGateway.Business.Throttle.Scheduler
//{
//    [DisallowConcurrentExecution]
//    public class RemoveExpireKeys : IJob
//    {
//        private readonly ILogger<RemoveExpireKeys> _logger;
//        private readonly IServiceProvider _services;
//        public RemoveExpireKeys(ILogger<RemoveExpireKeys> logger, IServiceProvider services)
//        {
//            _logger = logger;
//            _services = services;
//        }

//        public async Task Execute(IJobExecutionContext context)
//        {
//            var listOfBackupKeys = new Dictionary<string, object>();
//            try
//            {
//                using (var scope = _services.CreateScope())
//                {
//                    var throttleRepository = scope.ServiceProvider.GetRequiredService<IThrottleRepository>();
//                    var keys = await throttleRepository.GetKeysAsync(ThrottleHelper.ThrottleMatch);
//                    foreach (var item in keys)
//                    {
//                        var result = item.SplitThrottleKey();
//                        if (result.RulePeriodType == null || result.Date == 0)
//                            continue;

//                        if (ThrottleHelper.GenerateThrottleDate(result.RulePeriodType) > result.Date)
//                            await throttleRepository.RemoveAsync(item);
//                        else
//                        {
//                            if (SystemSettings.RequestManagerOptions.ThrottleDatabaseBackupDaily)
//                            {
//                                var throttle = await throttleRepository.FirstOrDefaultAsync(item);
//                                listOfBackupKeys.Add(item, throttle);
//                            }
//                        }
//                    }

//                    if (listOfBackupKeys.Count > 0)
//                    {
//                        var baseContext = scope.ServiceProvider.GetRequiredService<BaseContext>();
//                        var throttle = new Core.Business.Entities.Throttle
//                        {
//                            Data = listOfBackupKeys.ToJson(),
//                            DateTime = DateTime.Now
//                        };
//                        baseContext.Throttles.Add(throttle);
//                        baseContext.Throttles
//                            .RemoveRange(baseContext.Throttles.Where(a => a.DateTime < DateTime.Now.AddMonths(-1)));

//                        await baseContext.SaveChangesAsync();

//                        _logger.LogInformation("ThrottleDatabaseBackupDaily is Done.");
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"RemoveExpireKeys. Error: {ex.Message}.");
//            }

//            _logger.LogInformation("RemoveExpireKeys is Executed.");
//        }
//    }
//}

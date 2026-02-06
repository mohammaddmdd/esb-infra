using Serilog.Context;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Globalization;
using System.Threading;

namespace ServiceBus.ApiGateway.Core.Business.Options
{
    public static class SystemSettingsJobManager
    {
        private static readonly Timer Timer = new Timer(DoWork, null, Timeout.Infinite, 60000);
        private static DateTime _lastMediatorChangeDate = DateTime.MinValue;
        private static bool _runningFlag;
        private static readonly Semaphore RunningSemaphore = new Semaphore(1, 1);
        private static long RunCount;
        public static void Init()
        {
            try
            {
                using (LogContext.PushProperty(Constants.RequestId, $"SystemSettingsJobManagerRun: {RunCount}"))
                {

                    StaticLogger.Logger.Debug("SystemSettingsJobManager running.");

                    var now = DateTime.Now;
                    var startTime = SystemSettings.RequestManagerOptions.SystemSettingsJobStartTime;
                    if (TimeSpan.FromMilliseconds(SystemSettings.RequestManagerOptions.SystemSettingsJobInterval).TotalDays >= 1)
                    {
                        var today = now.Date.AddMinutes(startTime.TimeOfDay.TotalMinutes);
                        startTime = now <= today ? today : today.AddDays(1);
                    }
                    else
                    {
                        var dayIntervalMinutes = TimeSpan.FromMilliseconds(SystemSettings.RequestManagerOptions.SystemSettingsJobInterval).TotalMinutes;

                        if (now > startTime)
                        {
                            do
                            {
                                startTime = startTime.AddMinutes(dayIntervalMinutes);
                            }
                            while (startTime < now);
                        }
                        else
                        {
                            var timeSpan = new TimeSpan(0, int.Parse(dayIntervalMinutes.ToString(CultureInfo.InvariantCulture)), 0);
                            while (startTime > now && startTime.Subtract(now).TotalMinutes >= dayIntervalMinutes)
                            {
                                startTime = startTime.Subtract(timeSpan);
                            }
                        }
                    }

                    var dueTime = (int)(startTime - DateTime.Now).TotalMilliseconds;
                    Timer.Change(dueTime, SystemSettings.RequestManagerOptions.SystemSettingsJobInterval);
                }
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, "SystemSettingsJobManager Error.");
                throw;
            }
        }

        private static void DoWork(object state)
        {
            try
            {
                using (LogContext.PushProperty(Constants.RequestId, $"SystemSettingsJobManagerRun: {RunCount}"))
                {
                    RunCount++;
                    StaticLogger.Logger.Debug("Try to execute SystemSettingsJobManager.");

                    if (!_runningFlag)
                    {
                        RunningSemaphore.WaitOne();

                        if (_runningFlag)
                        {
                            RunningSemaphore.Release();
                            StaticLogger.Logger.Debug("Another Job is Running !!!??", "SystemSettingsJobManager Job is in running state.");
                            return;
                        }

                        _runningFlag = true;
                        RunningSemaphore.Release();
                    }
                    else
                    {
                        StaticLogger.Logger.Debug("Another SystemSettingsJobManager Job is Running !!!??", "SystemSettingsJobManager Job is in running state.");
                        return;
                    }
                    StaticLogger.Logger.Debug($"SystemSettingsJobManager is working.");
                    if (SystemSettings.RequestManagerOptions.SystemSettingsJobEnabled)
                    {
                        SystemSettings.UpdateSettings();
                    }
                    else
                    {
                        StaticLogger.Logger.Debug("SystemSettingsJobManager is disable.");
                    }

                    StaticLogger.Logger.Debug("SystemSettingsJobManager is finished.");
                    RunningSemaphore.WaitOne();
                    _runningFlag = false;
                    RunningSemaphore.Release();
                }
            }
            catch (Exception ex)
            {
                RunningSemaphore.WaitOne();
                _runningFlag = false;
                RunningSemaphore.Release();
                StaticLogger.Logger.Error(ex, ex.Message);
            }
        }


    }
}

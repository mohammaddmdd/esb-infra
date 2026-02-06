using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Throttle;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.Throttle
{
    public abstract class ThrottleService<TEntity>
    {
        protected readonly IThrottleHandler throttleHandler;
        protected readonly ILogger<ThrottleService<TEntity>> _logger;
        protected ThrottleService(IThrottleHandler throttleHandler, ILogger<ThrottleService<TEntity>> logger)
        {
            this.throttleHandler = throttleHandler;
            _logger = logger;
        }

        public async Task<bool> CheckLimitationsAsync(TEntity entity)
        {
            _logger.LogDebug("CheckLimitationsAsync.");

            var id = GetId(entity);
            var results = new Dictionary<RulePeriodType, bool>();
            string throttleCounter = null;
            var rules = IncludedRules(entity);
            if (rules.Count == 0)
                return true;

            foreach (var throttleRule in rules)
            {
                // check if unlimited
                if (throttleRule.CallsCount == null)
                {
                    results.Add(throttleRule.PeriodType, true);
                    continue;
                }

                string date = GetThrottleDate(throttleRule.PeriodType);
                throttleCounter = await throttleHandler.GetAsync(id, throttleRule.PeriodType, date);

                if (string.IsNullOrWhiteSpace(throttleCounter))
                    results.Add(throttleRule.PeriodType, true);
                else
                {
                    // check if limit is reached
                    if (Convert.ToInt64(throttleCounter) >= throttleRule.CallsCount)
                        return false;
                    else
                        results.Add(throttleRule.PeriodType, true);
                }
            }

            return results.All(t => t.Value);
        }

        public virtual async Task IncrementAsync(TEntity entity)
        {
            try
            {
                _logger.LogDebug("StartIncrThrottle");
                var id = GetId(entity);

                var rules = IncludedRules(entity);
                if (SystemSettings.RequestManagerOptions.AlwaysIncrementDailyThrottle && rules.All(a => a.PeriodType != RulePeriodType.Daily))
                    rules.Add(new SubscriptionApiRuleModel()
                    {
                        CallsCount = int.MaxValue,
                        PeriodType = RulePeriodType.Daily
                    });


                foreach (var throttleRule in rules)
                {
                    // check if unlimited
                    if (throttleRule.CallsCount == null)
                        if (throttleRule.PeriodType != RulePeriodType.Daily
                                || (!SystemSettings.RequestManagerOptions.AlwaysIncrementDailyThrottle && throttleRule.PeriodType == RulePeriodType.Daily))
                            continue;

                    string date = GetThrottleDate(throttleRule.PeriodType);
                    await throttleHandler.IncrementAsync(id, throttleRule.PeriodType, date);
                }
                _logger.LogDebug("IncrThrottleEnd");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "IncrementAsyncExc");
            }
        }

        protected abstract int GetId(TEntity entity);
        protected abstract List<SubscriptionApiRuleModel> IncludedRules(TEntity entity);
        static PersianCalendar pc = new PersianCalendar();

        private static KeyValuePair<int, string> DailyTrottleKey { get; set; } = new KeyValuePair<int, string>(pc.GetDayOfYear(DateTime.Now), GenerateThrottleDate(RulePeriodType.Daily));
        private static KeyValuePair<int, string> WeeklyTrottleKey { get; set; } = new KeyValuePair<int, string>(pc.GetWeekOfYear(DateTime.Now, CalendarWeekRule.FirstDay, DayOfWeek.Saturday), GenerateThrottleDate(RulePeriodType.Weekly));
        private static KeyValuePair<int, string> MonthlyTrottleKey { get; set; } = new KeyValuePair<int, string>(pc.GetMonth(DateTime.Now), GenerateThrottleDate(RulePeriodType.Monthly));
        public static string GetThrottleDate(RulePeriodType rulePeriodType)
        {
            switch (rulePeriodType)
            {
                case RulePeriodType.Daily:
                    if (DailyTrottleKey.Key == pc.GetDayOfYear(DateTime.Now))
                        return DailyTrottleKey.Value;
                    break;
                case RulePeriodType.Weekly:
                    if (WeeklyTrottleKey.Key == pc.GetWeekOfYear(DateTime.Now, CalendarWeekRule.FirstDay, DayOfWeek.Saturday))
                        return WeeklyTrottleKey.Value;
                    break;
                case RulePeriodType.Monthly:
                    if (MonthlyTrottleKey.Key == pc.GetMonth(DateTime.Now))
                        return MonthlyTrottleKey.Value;
                    break;
            }

            return GenerateThrottleDate(rulePeriodType);
        }
        private static string GenerateThrottleDate(RulePeriodType rulePeriodType)
        {
            var date = DateTime.Now;
            string period = string.Empty;

            switch (rulePeriodType)
            {
                case RulePeriodType.Daily:
                    period = pc.GetYear(date).ToString("000#") + pc.GetMonth(date).ToString("0#")
                           + pc.GetDayOfMonth(date).ToString("0#");
                    DailyTrottleKey = new KeyValuePair<int, string>(pc.GetDayOfYear(DateTime.Now), period);
                    break;
                case RulePeriodType.Weekly:
                    if (pc.GetMonth(date).ToString("0#") != "01" ||
                        pc.GetWeekOfYear(date, CalendarWeekRule.FirstDay, DayOfWeek.Saturday).ToString("0#") != "01")
                    {
                        period = pc.GetYear(date).ToString("000#")
                               + pc.GetWeekOfYear(date, CalendarWeekRule.FirstDay, DayOfWeek.Saturday).ToString("0#");
                    }
                    else
                    {
                        var dayOfWeek = pc.GetDayOfWeek(date) == DayOfWeek.Saturday ? 1 : ((int)pc.GetDayOfWeek(date)) + 2;
                        if (dayOfWeek == pc.GetDayOfMonth(date))
                            period = pc.GetYear(date).ToString("000#") + "01";
                        else
                            period = pc.GetYear(date.AddYears(-1)).ToString("000#") + "53";
                    }
                    WeeklyTrottleKey = new KeyValuePair<int, string>(pc.GetWeekOfYear(DateTime.Now, CalendarWeekRule.FirstDay, DayOfWeek.Saturday), period);
                    break;
                case RulePeriodType.Monthly:
                    period = pc.GetYear(date).ToString("000#") + pc.GetMonth(date).ToString("0#");
                    MonthlyTrottleKey = new KeyValuePair<int, string>(pc.GetMonth(DateTime.Now), period);
                    break;
            }

            return period;
        }
    }
}
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Throttle;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using ThrottleEntity = ServiceBus.ApiGateway.Core.Business.Entities.Throttle;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class ThrottleService : IThrottleService
    {
        private readonly BaseContext _context;
        private readonly IDashboardCacheService _cacheService;
        private readonly IThrottleExceptionFactory _throttleExceptionFactory;
        public ThrottleService(BaseContext context,
        IDashboardCacheService cacheService,
        IThrottleExceptionFactory throttleExceptionFactory
        )
        {
            _context = context;
            _cacheService = cacheService;
            _throttleExceptionFactory = throttleExceptionFactory;
        }

        public Task<List<ThrottleEntity>> GetThrottleListAsync()
        {
            return _context.Throttles
                           .AsNoTracking()
                           .Select(s => new ThrottleEntity
                           {
                               Id = s.Id,
                               DateTime = s.DateTime
                           }).ToListAsync();
        }

        public async Task DeleteThrottleAsync(Guid throttleId)
        {
            ThrottleEntity throttle = await _context.Throttles
                                            .FirstOrDefaultAsync(m => m.Id == throttleId);
            if (throttle == null)
                throw _throttleExceptionFactory.ThrottleNotFound(throttleId);

            try
            {
                _context.Throttles.Remove(throttle);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw _throttleExceptionFactory.InvalidThrottleDelete(throttleId, ex);
            }
        }

        public async Task BackupThrottleAsync()
        {
            var listOfBackupKeys = new Dictionary<string, object>();
            try
            {
                var keys = await _cacheService.BackupThrottleAsync(ThrottleHelper.ThrottleMatch);
                foreach (var item in keys)
                {
                    var result = item.SplitThrottleKey();
                    if (result.RulePeriodType == null || result.Date == 0)
                        continue;

                    if (ThrottleHelper.GenerateThrottleDate(result.RulePeriodType) > result.Date)
                        await _cacheService.RemoveAsync(item);
                    else
                    {
                        var value = await _cacheService.GetThrottleAsync(item);
                        if (value != null)
                            listOfBackupKeys.Add(item, value);
                    }
                }

                if (listOfBackupKeys.Count > 0)
                {
                    var throttle = new ThrottleEntity
                    {
                        Data = listOfBackupKeys.ToJson(),
                        DateTime = DateTime.Now
                    };

                    _context.Throttles.Add(throttle);
                    //await _context.SaveChangesAsync(true);

                    _context.Throttles
                           .RemoveRange(_context.Throttles.Where(a => a.DateTime < DateTime.Now.AddMonths(-1)));

                    await _context.SaveChangesAsync(true);
                }
            }
            catch (Exception ex)
            {
                throw _throttleExceptionFactory.BackupFailed(ex);
            }
        }

        public async Task RestoreThrottleAsync(Guid throttleId)
        {
            ThrottleEntity throttle = await _context.Throttles
                                            .FirstOrDefaultAsync(m => m.Id == throttleId);
            if (throttle == null)
                throw _throttleExceptionFactory.ThrottleNotFound(throttleId);

            try
            {
                var throttles = throttle.Data.JsonDeserialize<Dictionary<string, string>>();
                foreach (var item in throttles)
                {
                    var result = item.Key.SplitThrottleKey();
                    if (result.RulePeriodType == null || result.Date == 0)
                        continue;

                    if (ThrottleHelper.GenerateThrottleDate(result.RulePeriodType) > result.Date)
                        throttles.Remove(item.Key);
                }

                if (throttles.Count > 0)
                    await _cacheService.RestoreThrottleAsync(throttles);
            }
            catch (Exception ex)
            {
                throw _throttleExceptionFactory.RestoreFailed(throttleId, ex);
            }
        }

        public async Task<string> DownloadThrottleFilesAsync(Guid throttleId)
        {
            ThrottleEntity throttle = await _context.Throttles
                                           .FirstOrDefaultAsync(m => m.Id == throttleId);
            if (throttle == null)
                throw _throttleExceptionFactory.ThrottleNotFound(throttleId);

            return throttle.Data;
        }
    }
}
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class RegexRollService : IRegexRollService
    {
        private readonly BaseContext context;
        private readonly IDashboardCacheService cacheService;
        private readonly IMapper mapper;
        private readonly IRegexRollExceptionFactory _regexRollExceptionFactory;
        private readonly ILogger<RegexRollService> _logger;

        public RegexRollService(BaseContext context,
            IDashboardCacheService cacheService,
            IMapper mapper,
            IRegexRollExceptionFactory regexRollExceptionFactory,
            ILogger<RegexRollService> logger)
        {
            this.context = context;
            this.cacheService = cacheService;
            this.mapper = mapper;
            _regexRollExceptionFactory = regexRollExceptionFactory;
            _logger = logger;

        }

        public async Task AddRegexRollAsync(RegexRoll regexRoll)
        {
            _logger.LogInformation($"Starting AddRegexRollAsync. regexRoll : {regexRoll?.ToSafeJson()}");

            if (regexRoll.Id == Guid.Empty)
            {
                if (await context.RegexRolls.AnyAsync(a => a.Pattern == regexRoll.Pattern))
                {
                    _logger.LogWarning("Duplicate RegexRoll Pattern detected: Name: {Name}, Pattern: {Pattern}",
                        regexRoll?.Name, regexRoll?.Pattern);
                    throw _regexRollExceptionFactory.DuplicateRegexRoll(regexRoll.Name);
                }
            }
            else
            {
                if (await context.RegexRolls.AnyAsync(a => a.Id == regexRoll.Id))
                {
                    _logger.LogWarning("RegexRoll already exists, skipping: Id: {Id}", regexRoll?.Id);
                    return;
                }
            }

            try
            {
                context.RegexRolls.Add(regexRoll);
                await context.SaveChangesAsync(true);
                _logger.LogInformation("RegexRoll added successfully: Id: {Id}, Name: {Name}", regexRoll.Id, regexRoll.Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding RegexRoll: Name: {Name}, Id: {Id}", regexRoll?.Name, regexRoll?.Id);
                throw _regexRollExceptionFactory.InsertOrUpdateRegexRollError(regexRoll.Name, regexRoll.Id);
            }
        }

        public async Task<List<RegexRoll>> StageCreationOfRegexRollsAsync(List<RegexRoll> regexRolls)
        {
            _logger.LogInformation($"Starting StageCreationOfRegexRollsAsync. regexRolls : {regexRolls?.ToSafeJson()}");

            var existingRolls = await context.RegexRolls
                .Where(r => regexRolls.Select(x => x.Id).Contains(r.Id))
                .ToListAsync();

            var newRolls = regexRolls
                .Where(r => !existingRolls.Any(ex => ex.Id == r.Id))
                .ToList();

            if (!newRolls.Any())
            {
                _logger.LogWarning("No new RegexRolls to stage");
                return null;
            }

            var duplicateNames = await context.RegexRolls
                .Where(r => newRolls.Select(nr => nr.Pattern).Contains(r.Pattern))
                .Select(r => r.Pattern)
                .ToListAsync();

            if (duplicateNames.Any())
            {
                _logger.LogWarning("Duplicate RegexRoll patterns detected.");
                throw _regexRollExceptionFactory.DuplicateRegexRoll(string.Join(", ", duplicateNames));
            }

            if (newRolls != null && newRolls.Any())
            {
                _logger.LogInformation("Staging {Count} new RegexRolls", newRolls.Count);
                context.RegexRolls.AddRange(newRolls);
            }

            return newRolls;
        }

        public async Task<List<RegexRoll>> GetRegexRollListAsync()
        {
            _logger.LogInformation("Starting GetRegexRollListAsync");
            var res = await context.RegexRolls.OrderByDescending(x => x.UpdatedAt).ToListAsync();
            _logger.LogInformation("GetRegexRollListAsync completed: Count: {Count}", res.Count);
            return res;
        }
        public async Task<RegexRoll> GetRegexRollWithDetailsAsync(Guid regexRollId)
        {
            _logger.LogInformation("Starting GetRegexRollWithDetailsAsync: regexRollId: {RegexRollId}", regexRollId);

            var RegexRoll = await context
                .RegexRolls
                .FirstOrDefaultAsync(a => a.Id == regexRollId);

            if (RegexRoll == null)
            {
                _logger.LogWarning("RegexRoll not found: regexRollId: {RegexRollId}", regexRollId);
                throw _regexRollExceptionFactory.RegexRollNotFound(regexRollId);
            }

            _logger.LogInformation($"RegexRoll found: RegexRoll : {RegexRoll.ToSafeJson()}");
            return RegexRoll;
        }
        public async Task<RegexRoll> UpdateRegexRollAsync(string name, Guid id, string pattern, string description)
        {
            _logger.LogInformation("Starting UpdateRegexRollAsync: Id: {Id}, Name: {Name}, Pattern: {Pattern}",
                id, name, pattern);

            var regexRoll = await context.RegexRolls
                .Include("ModuleApiRegexes")
                .Include("ModuleApiRegexes.ModuleApi")
                .Include("MediatorRegexs")
                .Include("MediatorRegexs.Mediator")
                .Include("MediatorRegexs.Mediator.ModuleApiSteps")
                .Include("MediatorRegexs.Mediator.ModuleApiSteps.ModuleApi")
                .FirstOrDefaultAsync(c => c.Id == id);

            if (regexRoll == null)
            {
                _logger.LogWarning("RegexRoll not found for update: Id: {Id}", id);
                throw _regexRollExceptionFactory.RegexRollNotFound(id);
            }

            _logger.LogInformation("RegexRoll found for update: Id: {Id}, CurrentName: {CurrentName}", id, regexRoll.Name);

            if (await context.RegexRolls.AnyAsync(a => a.Name == name && a.Pattern == pattern && a.Id != id))
            {
                _logger.LogWarning("Duplicate RegexRoll detected during update: Name: {Name}, Pattern: {Pattern}", name, pattern);
                throw _regexRollExceptionFactory.DuplicateRegexRoll(name);
            }

            regexRoll.Name = name;
            regexRoll.Pattern = pattern;
            regexRoll.Description = description;


            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation("RegexRoll updated successfully: Id: {Id}, Name: {Name}", id, name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating RegexRoll: Id: {Id}", id);
                throw;
            }
            finally
            {
                await RemoveApiFromCache(regexRoll);
            }

            return regexRoll;
        }

        private async Task RemoveApiFromCache(RegexRoll regexRoll)
        {
            _logger.LogInformation($"Starting RemoveApiFromCache for RegexRoll. regexRoll {regexRoll?.ToSafeJson()}");

            if (regexRoll.ModuleApiRegexes != null && regexRoll.ModuleApiRegexes.Any())
            {
                var apis = context.ModuleApis
                    .AsEnumerable()
                    .Where(a => regexRoll.ModuleApiRegexes.Any(b => b.ModuleApi.Id == a.Id));

                _logger.LogInformation("Removing cache for ModuleApis");
                foreach (var item in apis)
                    await cacheService.RemoveModuleApiAsync(item.ModuleId, new Core.Business.Models.ModuleApiModel() { Id = item.Id, ApiUrl = item.ApiUrl });
            }

            if (regexRoll.MediatorRegexs != null && regexRoll.MediatorRegexs.Any())
            {
                var apiSteps = context
                    .Mediators
                    .Include(a => a.ModuleApiSteps)
                    .Include("ModuleApiSteps.ModuleApi")
                    .AsEnumerable()
                    .Where(a => regexRoll.MediatorRegexs.Any(b => b.Mediator.Id == a.Id))
                    .SelectMany(a => a.ModuleApiSteps.Where(s => s.ModuleApi != null));

                _logger.LogInformation("Removing cache for ApiSteps.");
                foreach (var step in apiSteps)
                    await cacheService.RemoveModuleApiAsync(step.ModuleApi.ModuleId, new Core.Business.Models.ModuleApiModel() { Id = step.ModuleApi.Id, ApiUrl = step.ModuleApi.ApiUrl });
            }
        }

        public async Task DeleteRegexRollAsync(Guid RegexRollId)
        {
            _logger.LogInformation("Starting DeleteRegexRollAsync: RegexRollId: {RegexRollId}", RegexRollId);

            RegexRoll regexRoll = await context
              .RegexRolls
                .Include("ModuleApiRegexes")
                .Include("ModuleApiRegexes.ModuleApi")
                .Include("MediatorRegexs")
                .Include("MediatorRegexs.Mediator")
                .Include("MediatorRegexs.Mediator.ModuleApiSteps")
                .Include("MediatorRegexs.Mediator.ModuleApiSteps.ModuleApi")
              .FirstOrDefaultAsync(m => m.Id == RegexRollId);

            if (regexRoll == null)
            {
                _logger.LogWarning("RegexRoll not found for deletion: RegexRollId: {RegexRollId}", RegexRollId);
                throw _regexRollExceptionFactory.RegexRollNotFound(RegexRollId);
            }

            _logger.LogInformation("RegexRoll found for deletion: Id: {Id}, Name: {Name}", RegexRollId, regexRoll.Name);

            context.RegexRolls.Remove(regexRoll);
            try
            {

                try
                {
                    await context.SaveChangesAsync(true);
                    _logger.LogInformation("RegexRoll deleted successfully: RegexRollId: {RegexRollId}", RegexRollId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "SaveChangeError while deleting RegexRoll: RegexRollId: {RegexRollId}", RegexRollId);
                    throw;
                }
                finally
                {
                    await RemoveApiFromCache(regexRoll);
                }


            }
            catch (DbUpdateException exception)
            {
                _logger.LogError(exception, "DbUpdateException while deleting RegexRoll: RegexRollId: {RegexRollId}", RegexRollId);
                throw _regexRollExceptionFactory.InvalidRegexRollDelete(regexRoll.Name, RegexRollId);
            }



            //await cacheService.RemoveRegexRollAsync(RegexRollId);
        }
    }
}
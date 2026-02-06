using AutoMapper;
using Microsoft.AspNetCore.Http;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.Dashboard.Core.Business.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.Core.Business.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Infra.MediatorWatcher;
using System.Diagnostics;
using ServiceBus.ApiGateway.Core.Business.ObjectStorage;
using ServiceBus.ApiGateway.Core.Business.Options;
using Microsoft.Extensions.Configuration;
using System.Configuration;
using ServiceBus.ApiGateway.Business.Service;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class MediatorService : IMediatorService
    {
        private readonly BaseContext context;
        private readonly IDashboardCacheService cacheService;
        private readonly IMapper mapper;
        private readonly IEndpointService _endpointService;
        private readonly MediatorsSettingOption _mediatorsSettingOption;
        private IConfiguration _configuration { get; }
        private readonly IRegexRollService _regexRollService;
        private readonly IMediatorExceptionFactory _mediatorExceptionFactory;
        private readonly IMediatorRegexExceptionFactory _mediatorRegexExceptionFactory;
        private readonly IObjectStorageManagement objectStorageManagement;
        private readonly ILogger<MediatorService> _logger;
        private readonly IBulkUpdateFieldService _bulkUpdateFieldService;

        public MediatorService(
            BaseContext context,
            IDashboardCacheService cacheService,
            IMapper mapper,
            IEndpointService endpointService,
            IRegexRollService regexRollService,
            MediatorsSettingOption mediatorsSettingOption,
            IMediatorExceptionFactory mediatorExceptionFactory,
            IMediatorRegexExceptionFactory mediatorRegexExceptionFactory,
            IObjectStorageManagement objectStorageManagement,
            ILogger<MediatorService> logger,
            IConfiguration configuration,
            IBulkUpdateFieldService bulkUpdateFieldService)
        {
            this.context = context;
            this.cacheService = cacheService;
            this.mapper = mapper;
            _mediatorExceptionFactory = mediatorExceptionFactory;
            _mediatorRegexExceptionFactory = mediatorRegexExceptionFactory;
            this.objectStorageManagement = objectStorageManagement;
            _endpointService = endpointService;
            _regexRollService = regexRollService;
            _mediatorsSettingOption = mediatorsSettingOption;
            _logger = logger;
            _configuration = configuration;
            _bulkUpdateFieldService = bulkUpdateFieldService;
        }

        public async Task<Core.Business.Entities.Mediator> AddMediatorAsync(MediatorCreateModel mediatorCreateModel)
        {
            _logger.LogInformation($"Starting AddMediatorAsync: mediatorCreateModel: {mediatorCreateModel?.ToSafeJson()}");

            var mediator = new Core.Business.Entities.Mediator();

            if (mediatorCreateModel.Guid == Guid.Empty)
            {
                if (await context.Mediators.AnyAsync(a => a.NameSpace == mediatorCreateModel.Namespace))
                    throw _mediatorExceptionFactory.DuplicateMediator(mediatorCreateModel.Name);
            }
            else
            {
                if (await context.Mediators.AnyAsync(a => a.Id == mediatorCreateModel.Guid))
                {
                    _logger.LogInformation($"Mediator already exists and cannot add this as new mediator . mediatorId: {mediatorCreateModel.Guid}");
                    return null;
                }
            }

            try
            {
                var endpoint = await context.RequestEndPoints.Where(x => x.Id == mediatorCreateModel.EndpointAddressId).FirstOrDefaultAsync();
                mediator.AttachPath = mediatorCreateModel.AttachPath;
                mediator.Name = mediatorCreateModel.Name;
                mediator.NameSpace = mediatorCreateModel.Namespace;
                mediator.RequestTimeout = mediatorCreateModel.RequestTimeout;
                mediator.Reversible = mediatorCreateModel.Reversible;
                mediator.SkipProviderErrors = mediatorCreateModel.SkipProviderErrors;
                mediator.MediatorType = (MediatorType)mediatorCreateModel.MediatorType;
                mediator.Zone = mediatorCreateModel.Zone;
                mediator.UsingVersion = mediatorCreateModel.UsingVersion;

                if (endpoint != null)
                {
                    mediator.RequestEndPoint = endpoint;
                    _logger.LogInformation($"Endpoint fetched for adding new mediator . EndpointId : {endpoint.Id} , newMediatorNameSpace : {mediatorCreateModel.Namespace}");
                }


                if (mediatorCreateModel.Guid != Guid.Empty)
                    mediator.Id = mediatorCreateModel.Guid;

                context.Mediators.Add(mediator);
                await context.SaveChangesAsync(true);

                _logger.LogInformation($"Mediator added successfully: mediatorId: {mediator.Id}, namespace: {mediator.NameSpace}");

                return mediator;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Add Mediator Error: {ex.Message}");
                throw _mediatorExceptionFactory.InsertOrUpdateMediatorError(mediator.NameSpace, mediator.Id);
            }
        }
        public async Task<Core.Business.Entities.Mediator> StageCreatingMediatorOperationAsync(MediatorCreateModel mediatorCreateModel,
            RequestEndPoint requestEndPoint)
        {
            _logger.LogInformation($"Starting StageCreatingMediatorOperationAsync: mediatorCreateModel: {mediatorCreateModel?.ToSafeJson()}");

            var existingMediator = await CheckExistingMediatorBeforeCreate(mediatorCreateModel);
            if (existingMediator != null)
            {
                _logger.LogInformation($"Existing mediator found: mediatorId: {existingMediator.Id}");
                return existingMediator;
            }

            var mediator = new Core.Business.Entities.Mediator()
            {
                AttachPath = mediatorCreateModel.AttachPath,
                Name = mediatorCreateModel.Name,
                NameSpace = mediatorCreateModel.Namespace,
                RequestTimeout = mediatorCreateModel.RequestTimeout,
                Reversible = mediatorCreateModel.Reversible,
                SkipProviderErrors = mediatorCreateModel.SkipProviderErrors,
                MediatorType = (MediatorType)mediatorCreateModel.MediatorType,
                Zone = mediatorCreateModel.Zone,
                UsingVersion = mediatorCreateModel.UsingVersion
            };

            if (requestEndPoint != null)
                mediator.RequestEndPoint = requestEndPoint;

            if (mediatorCreateModel.Guid != Guid.Empty)
                mediator.Id = mediatorCreateModel.Guid;

            context.Mediators.Add(mediator);

            _logger.LogInformation($"Mediator staged for creation: namespace: {mediator.NameSpace}");

            return mediator;
        }

        private async Task<Core.Business.Entities.Mediator> CheckExistingMediatorBeforeCreate(MediatorCreateModel mediatorModel)
        {
            if (mediatorModel.Guid == Guid.Empty)
            {
                if (await context.Mediators.AnyAsync(a => a.NameSpace == mediatorModel.Namespace))
                    throw _mediatorExceptionFactory.DuplicateMediator(mediatorModel.Name);
            }
            else
            {
                if (await context.Mediators.AnyAsync(a => a.Id == mediatorModel.Guid))
                    return await context.Mediators.FirstOrDefaultAsync(a => a.Id == mediatorModel.Guid);
            }

            if (await context.Mediators.AnyAsync(a => a.NameSpace == mediatorModel.Namespace))
                throw _mediatorExceptionFactory.DuplicateMediator(mediatorModel.Name);

            return null;
        }

        public Task<List<Core.Business.Entities.Mediator>> GetMediatorListAsync()
        {
            return context.Mediators.Include(x => x.RequestEndPoint).OrderByDescending(x => x.UpdatedAt).ToListAsync();            //return context.Mediators.Include(x => x.RequestEndPoint).OrderByDescending(x => x.UpdatedAt).ToListAsync();

        }
        public Task<List<Core.Business.Entities.Mediator>> GetMediatorListWithMediatorTypeAsync(int mediatorType)
        {
            return context.Mediators.Where(s => (int)s.MediatorType == mediatorType).Include(x => x.RequestEndPoint).OrderByDescending(x => x.UpdatedAt).ToListAsync();            //return context.Mediators.Include(x => x.RequestEndPoint).OrderByDescending(x => x.UpdatedAt).ToListAsync();

        }

        public async Task<List<MediatorRegex>> GetMediatorRegexListAsync(Guid mediatorId)
        {
            return await context.MediatorRegexs.Include(a => a.RegexRoll).Where(a => a.Mediator.Id == mediatorId).OrderByDescending(x => x.UpdatedAt).ToListAsync();
        }


        public async Task<Core.Business.Entities.Mediator> GetMediatorWithDetailsAsync(Guid mediatorId)
        {
            _logger.LogInformation($"Starting GetMediatorWithDetailsAsync: mediatorId: {mediatorId}");

            var mediator = await context
                .Mediators
                .Include(a => a.MediatorRegexs).Include(X => X.RequestEndPoint)
                .FirstOrDefaultAsync(a => a.Id == mediatorId);

            if (mediator == null)
            {
                throw _mediatorExceptionFactory.MediatorNotFound(mediatorId);
            }

            _logger.LogInformation($"Mediator with details fetched successfully: mediatorId: {mediatorId}, namespace: {mediator.NameSpace}");

            return mediator;
        }

        public async Task UpdateMediatorRegexAsync(Guid mediatorId, MediatorRegexUpdateModel mediatorRegexUpdateModel)
        {
            _logger.LogInformation($"Starting UpdateMediatorRegexAsync: mediatorId: {mediatorId}, mediatorRegexUpdateModel: {mediatorRegexUpdateModel?.ToSafeJson()}");

            Core.Business.Entities.Mediator mediator = await context.Mediators
                .Where(m => m.Id == mediatorId).FirstOrDefaultAsync();

            if (mediator == null)
                throw _mediatorExceptionFactory.MediatorNotFound(mediatorId);

            _logger.LogInformation($"Mediator fetched successfully . MediatorId : {mediatorId}");

            var mediatorRegex = await context.MediatorRegexs
                .Include(x => x.Mediator)
                .Where(m =>
              m.RegexInput == mediatorRegexUpdateModel.RegexInput
              && m.LogPort == mediatorRegexUpdateModel.LogPort
              && m.Mediator.Id == mediatorId
              && m.Id != mediatorRegexUpdateModel.Id
              ).FirstOrDefaultAsync();

            if (mediatorRegex != null)
                throw _mediatorRegexExceptionFactory.DuplicateRegexForInput(mediatorRegex.RegexInput);

            var tobeModified = await context.MediatorRegexs
                .Include(x => x.Mediator.ModuleApiSteps)
                .ThenInclude(s => s.ModuleApi)
                .Include(x => x.RegexRoll)
                .Where(m => m.Id == mediatorRegexUpdateModel.Id).FirstOrDefaultAsync();

            if (tobeModified == null)
                throw _mediatorRegexExceptionFactory.MediatorRegexNotFound(tobeModified.Id);

            _logger.LogInformation($"MediatorRegex is in updateing properties process. MediatorRegexId : {mediatorRegexUpdateModel.Id}");

            tobeModified.LogPort = mediatorRegexUpdateModel.LogPort;
            tobeModified.RegexInput = mediatorRegexUpdateModel.RegexInput;
            tobeModified.ReplacePattern = mediatorRegexUpdateModel.ReplacePattern;
            tobeModified.IsActive = mediatorRegexUpdateModel.IsActive;
            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"MediatorRegex updated successfully: regexId: {tobeModified.Id}, mediatorId: {mediatorId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
                throw;
            }
            finally
            {
                await RemoveCacheKeyes(tobeModified);
            }
        }

        public async Task<bool> BulkUpdateRegexEnabledFieldAsync(Guid mediatorId, IEnumerable<Guid> regexIds, bool enabled, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation($"Starting BulkUpdateRegexEnabledFieldAsync: mediatorId: {mediatorId}, regexIdsCount: {regexIds?.Count() ?? 0}, enabled: {enabled}");

            Core.Business.Entities.Mediator mediator = await context.Mediators
                .Where(m => m.Id == mediatorId).FirstOrDefaultAsync();

            if (mediator == null)
                throw _mediatorExceptionFactory.MediatorNotFound(mediatorId);

            _logger.LogInformation($"Mediator fetched successfully . MediatorId : {mediatorId}");

            var mediatorRegexex = await context.MediatorRegexs
                .Include(x => x.Mediator)
                .Where(x => x.Mediator.Id == mediatorId && regexIds.Contains(x.Id))
                .ToListAsync(cancellationToken);

            if (mediatorRegexex == null || !mediatorRegexex.Any())
                throw new ArgumentException("Not any regexes associated to the given ids and mediatorId were found");

            if (mediatorRegexex.Count < regexIds.Count())
                throw new ArgumentException("Some of the requested regexes associated to the given ids and mediatorId not found.");

            _logger.LogInformation($"Found {mediatorRegexex.Count} mediator regexes to update: mediatorId: {mediatorId}");

            bool result = false;

            try
            {
                result = await _bulkUpdateFieldService.UpdateAsync<MediatorRegex, Guid, bool>(context, regexIds, enabled,
                x => x.Id, x => x.IsActive, cancellationToken: cancellationToken);

                _logger.LogInformation($"Bulk update completed successfully: mediatorId: {mediatorId}, updatedCount: {mediatorRegexex.Count}, enabled: {enabled}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "error while bulk updating");
                throw;
            }
            finally
            {
                List<Task> cacheTasks = new();

                foreach (var regex in mediatorRegexex)
                {
                    cacheTasks.Add(RemoveCacheKeyes(regex));
                }

                try
                {
                    await Task.WhenAll(cacheTasks);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "error while bulk deleting mediator regexes caches.");
                    throw;
                }
            }

            return result;
        }

        public async Task<MediatorRegex> AddMediatorRegexAsync(MediatorRegexCreateModel mediatorRegexCreateModel, bool importedFromFile, bool flushRedis = true)
        {
            _logger.LogInformation($"Starting AddMediatorRegexAsync: mediatorRegexCreateModel: {mediatorRegexCreateModel?.ToSafeJson()} , importedFromFile: {importedFromFile}");

            var mediatorRegex = new MediatorRegex();

            if (await context.MediatorRegexs.AnyAsync(m => m.RegexInput == mediatorRegexCreateModel.RegexInput &&
                  m.LogPort == mediatorRegexCreateModel.LogPort &&
                  m.Mediator.Id == mediatorRegexCreateModel.MediatorId
                  && m.RegexRoll.Id == mediatorRegexCreateModel.RegexRollId))
            {
                if (!importedFromFile)
                    throw _mediatorRegexExceptionFactory.DuplicateRegexForInput(mediatorRegexCreateModel.RegexInput);
                else
                {
                    _logger.LogInformation($"Duplicate mediator regex found during import, skipping: mediatorId: {mediatorRegexCreateModel.MediatorId}, regexInput: {mediatorRegexCreateModel.RegexInput}");
                    return null;
                }
            }

            try
            {
                mediatorRegex.LogPort = mediatorRegexCreateModel.LogPort;
                mediatorRegex.Mediator = context.Mediators
                    .Include(x => x.ModuleApiSteps)
                    .ThenInclude(s => s.ModuleApi)
                    .Single(x => x.Id == mediatorRegexCreateModel.MediatorId);

                mediatorRegex.RegexRoll = context.RegexRolls.Single(x => x.Id == mediatorRegexCreateModel.RegexRollId);
                mediatorRegex.RegexInput = mediatorRegexCreateModel.RegexInput;
                mediatorRegex.ReplacePattern = mediatorRegexCreateModel.ReplacePattern;
                mediatorRegex.IsActive = mediatorRegexCreateModel.IsActive;

                context.MediatorRegexs.Add(mediatorRegex);

                try
                {
                    await context.SaveChangesAsync(true);
                    _logger.LogInformation($"MediatorRegex added successfully: regexId: {mediatorRegex.Id}, mediatorId: {mediatorRegexCreateModel.MediatorId}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "SaveChangeError");
                    throw;
                }
                finally
                {
                    if (flushRedis)
                        await RemoveCacheKeyes(mediatorRegex);
                }

                return mediatorRegex;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Insert MediatorRegex Error: {ex.Message}");
                throw _mediatorRegexExceptionFactory.InsertOrUpdateMediatorRegexError(mediatorRegex.RegexInput, mediatorRegex.Id);
            }
        }

        public async Task<MediatorRegex> StageMediatorRegexChangesAsync(MediatorRegexCreateModel mediatorRegexCreateModel,
            Core.Business.Entities.Mediator mediator,
            RegexRoll regexRoll,
            bool importedFromFile)
        {
            _logger.LogInformation($"Starting StageMediatorRegexChangesAsync: mediatorId: {mediatorRegexCreateModel?.MediatorId}, regexInput: {mediatorRegexCreateModel?.RegexInput}, importedFromFile: {importedFromFile}");

            if (await context.MediatorRegexs.AnyAsync(m => m.RegexInput == mediatorRegexCreateModel.RegexInput &&
                  m.LogPort == mediatorRegexCreateModel.LogPort &&
                  m.Mediator.Id == mediatorRegexCreateModel.MediatorId &&
                  m.RegexRoll.Id == mediatorRegexCreateModel.RegexRollId))
            {
                if (!importedFromFile)
                    throw _mediatorRegexExceptionFactory.DuplicateRegexForInput(mediatorRegexCreateModel.RegexInput);
                else
                {
                    _logger.LogInformation($"Duplicate mediator regex found during import, skipping: mediatorId: {mediatorRegexCreateModel.MediatorId}");
                    return null;
                }
            }

            var mediatorRegex = new MediatorRegex()
            {
                LogPort = mediatorRegexCreateModel.LogPort,
                Mediator = mediator,
                RegexRoll = regexRoll,
                RegexInput = mediatorRegexCreateModel.RegexInput,
                ReplacePattern = mediatorRegexCreateModel.ReplacePattern,
                IsActive = mediatorRegexCreateModel.IsActive
            };

            context.MediatorRegexs.Add(mediatorRegex);

            _logger.LogInformation($"MediatorRegex staged for creation: mediatorId: {mediator?.Id}, regexInput: {mediatorRegexCreateModel.RegexInput}");

            return mediatorRegex;
        }

        public async Task<Core.Business.Entities.Mediator> UpdateMediatorAsync(string name, Guid id, string attachPath, string @namespace, Guid endpointAddressId, bool reversible, bool timeOutStatus, string zone, int requestTimeout, int mediatorType, string usingVersion)
        {
            _logger.LogInformation($"Starting UpdateMediatorAsync: mediatorId: {id}, name: {name}, namespace: {@namespace}, mediatorType: {mediatorType}");

            var mediator = await context.Mediators
                .Include(x => x.RequestEndPoint).FirstOrDefaultAsync(c => c.Id == id);
            if (mediator == null)
                throw _mediatorExceptionFactory.MediatorNotFound(id);

            if (await context.Mediators.AnyAsync(a => a.NameSpace == @namespace && a.Id != id))
                throw _mediatorExceptionFactory.DuplicateMediator(mediator.Name);

            _logger.LogInformation($"Mediator fetched and founded successfully for update. MediatorId : ");

            mediator.Name = name;
            mediator.NameSpace = @namespace;
            mediator.AttachPath = attachPath;
            mediator.RequestEndPoint = context.RequestEndPoints.Where(x => x.Id == endpointAddressId).FirstOrDefault();
            mediator.Reversible = Convert.ToInt32(reversible);
            mediator.SkipProviderErrors = Convert.ToInt32(timeOutStatus);
            mediator.RequestTimeout = requestTimeout;
            mediator.Zone = zone;
            mediator.MediatorType = (MediatorType)mediatorType;
            mediator.UsingVersion = usingVersion;

            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"Mediator updated successfully: mediatorId: {id}, namespace: {@namespace}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
                throw;
            }
            finally
            {
                await RemoveMediatorCacheKeyes(mediator);
            }

            return mediator;
        }
        public async Task DeleteMediatorAsync(Guid mediatorId)
        {
            _logger.LogInformation($"Starting DeleteMediatorAsync: mediatorId: {mediatorId}");

            Core.Business.Entities.Mediator mediator = await context.Mediators
                .Include(c => c.RequestEndPoint)
              .FirstOrDefaultAsync(m => m.Id == mediatorId);

            if (mediator == null)
                throw _mediatorExceptionFactory.MediatorNotFound(mediatorId);

            _logger.LogInformation($"Mediator found for deletion: mediatorId: {mediatorId}, namespace: {mediator.NameSpace}");

            context.Mediators.Remove(mediator);
            try
            {
                try
                {
                    await context.SaveChangesAsync(true);
                    _logger.LogInformation($"Mediator deleted successfully: mediatorId: {mediatorId}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "SaveChangeError");
                    throw;
                }
                finally
                {
                    await RemoveMediatorCacheKeyes(mediator);
                }
            }
            catch (DbUpdateException exception)
            {
                throw _mediatorExceptionFactory.InvalidMediatorDelete(mediator.Name, mediatorId);
            }
        }

        public async Task DeleteMediatorRegexAsync(Guid mediatorRegexId)
        {
            _logger.LogInformation($"Starting DeleteMediatorRegexAsync: mediatorRegexId: {mediatorRegexId}");

            MediatorRegex mediatorRegex = await context.MediatorRegexs
              .Include(x => x.Mediator)
              .Include(x => x.Mediator.ModuleApiSteps)
              .ThenInclude(s => s.ModuleApi)
              .Include(x => x.RegexRoll)
              .FirstOrDefaultAsync(m => m.Id == mediatorRegexId);

            if (mediatorRegex == null)
                throw _mediatorRegexExceptionFactory.MediatorRegexNotFound(mediatorRegexId);

            _logger.LogInformation($"MediatorRegex found for deletion: mediatorRegexId: {mediatorRegexId}, mediatorId: {mediatorRegex.Mediator?.Id}");

            context.MediatorRegexs.Remove(mediatorRegex);
            try
            {
                try
                {
                    await context.SaveChangesAsync(true);
                    _logger.LogInformation($"MediatorRegex deleted successfully: mediatorRegexId: {mediatorRegexId}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "SaveChangeError");
                    throw;
                }
                finally
                {
                    await RemoveCacheKeyes(mediatorRegex);
                }
            }
            catch (DbUpdateException exception)
            {
                throw _mediatorRegexExceptionFactory.InvalidMediatorRegexDelete(mediatorRegexId, mediatorRegex.RegexInput);
            }

        }

        public async Task RemoveCacheKeyes(List<MediatorRegex> mediatorRegexes)
        {
            if (mediatorRegexes != null && mediatorRegexes.Any())
                foreach (var mediatorRegex in mediatorRegexes)
                    await RemoveCacheKeyes(mediatorRegex);
        }

        private async Task RemoveCacheKeyes(MediatorRegex mediatorRegex)
        {
            foreach (var item in mediatorRegex.Mediator.ModuleApiSteps.ToList())
                await cacheService.RemoveModuleApiAsync(item.ModuleApi.ModuleId, new ModuleApiModel { Id = item.ModuleApi.Id, ApiUrl = item.ModuleApi.ApiUrl });
        }
        private async Task RemoveMediatorCacheKeyes(Core.Business.Entities.Mediator mediator)
        {

            var apiSteps = await context.ModuleApiSteps
                  .Include(x => x.ModuleApi)
                  .Include(x => x.Mediator)
                 .Where(x => x.Mediator.Id == mediator.Id && x.ModuleApi != null)
                 .ToListAsync();

            if (apiSteps != null && apiSteps.Count > 0)
                foreach (var step in apiSteps
                    .Where(x => x.ModuleApi != null))
                    await cacheService.RemoveModuleApiAsync(step.ModuleApi.ModuleId, new ModuleApiModel { Id = step.ModuleApi.Id, ApiUrl = step.ModuleApi.ApiUrl });


            //if (mediator.RequestEndPoint != null)
            //    await cacheService.RemoveEndpoinAsync(mediator.RequestEndPoint.Id);

            //await cacheService.RemoveMediatorAsync(mediator.Id);

        }

        public async Task<string> DownloadAsync()
        {
            _logger.LogInformation($"Starting DownloadAsync for Mediators and their details.");

            var mediatorList = await context.Mediators.Include(x => x.RequestEndPoint).ToListAsync();
            var regexRollList = await context.RegexRolls.ToListAsync();
            var endPointList = await context.RequestEndPoints.ToListAsync();
            var mediatorRegexList = await context.MediatorRegexs.ToListAsync();

            _logger.LogInformation($"Data fetched for download: mediatorsCount: {mediatorList.Count}, regexRollsCount: {regexRollList.Count}, endpointsCount: {endPointList.Count}, mediatorRegexesCount: {mediatorRegexList.Count}");

            var response = new
            {
                mediatorList = mediatorList.Select(mediator => new
                {
                    Guid = mediator.Id,
                    mediator.Name,
                    Namespace = mediator.NameSpace,
                    mediator.Reversible,
                    mediator.SkipProviderErrors,
                    mediator.Zone,
                    mediator.RequestTimeout,
                    mediator.AttachPath,
                    mediator.MediatorType,
                    EndpointAddressId = mediator.RequestEndPoint?.Id,
                    mediator.UsingVersion

                }),
                regexRollList = regexRollList.Select(regexRoll => new
                {
                    regexRoll.Id,
                    regexRoll.Name,
                    regexRoll.Description,
                    regexRoll.Pattern,
                }),
                mediatorRegexList = mediatorRegexList.Select(regex => new
                {
                    MediatorId = regex.Mediator.Id,
                    RegexRollId = regex.RegexRoll.Id,
                    regex.RegexInput,
                    regex.LogPort,
                    regex.ReplacePattern,
                }),
                endpointList = endPointList.Select(endpoint => new
                {
                    endpoint.Address,
                    endpoint.Id,
                    endpoint.Name
                })
            };

            var json = response.ToSafeJson();

            _logger.LogInformation($"Download completed successfully: jsonLength: {json?.Length ?? 0} characters");

            return json;

        }

        public async Task ImportAsync(string fileString)
        {
            _logger.LogInformation($"Starting ImportAsync Mediator . fileStringLength: {fileString?.Length ?? 0} characters");

            try
            {
                var desetilizedModel = fileString.JsonDeserialize<DeserilizedModel>();  //serializer.De<DeserilizedModel>(fileString);

                _logger.LogInformation($"File deserialized successfully: endpointsCount: {desetilizedModel?.endpointList?.Count ?? 0}, regexRollsCount: {desetilizedModel?.regexRollList?.Count ?? 0}, mediatorsCount: {desetilizedModel?.mediatorList?.Count ?? 0}, mediatorRegexesCount: {desetilizedModel?.mediatorRegexList?.Count ?? 0}");

                foreach (var endpoint in desetilizedModel.endpointList)
                {
                    await _endpointService.AddEndpointAsync(endpoint, true);
                }
                foreach (var regexRoll in desetilizedModel.regexRollList)
                {
                    await _regexRollService.AddRegexRollAsync(regexRoll);
                }
                foreach (var mediator in desetilizedModel.mediatorList)
                {
                    await AddMediatorAsync(mediator);
                }
                foreach (var mediatorRegex in desetilizedModel.mediatorRegexList)
                {
                    await AddMediatorRegexAsync(mediatorRegex, true);
                }

                _logger.LogInformation($"Import (endPoint , mediator , regexRollList , medaitorRegexRoll) completed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Import Error: {ex.Message}");
                _mediatorExceptionFactory.InvalidFile();
            }

        }

        public async Task TransferAsync(IFormFile file)
        {
            _logger.LogInformation($"Starting TransferAsync mediator: fileName: {file?.FileName}, fileSize: {file?.Length ?? 0} bytes");

            try
            {
                if (!_mediatorsSettingOption.LoadMediatorsFromDB)
                {
                    var path = _mediatorsSettingOption.MediatorsFilePath;
                    if (file.Length > 0)
                    {
                        if (!Directory.Exists(path))
                        {
                            Directory.CreateDirectory(path);
                        }
                        var filePath = Path.Combine(path, file.FileName);
                        using (var fileStream = new FileStream(filePath, FileMode.OpenOrCreate))
                        {
                            await file.CopyToAsync(fileStream);
                        }

                        _logger.LogInformation($"Mediator file transferred successfully to file system: path: {path}");
                    }
                }
                else
                {
                    _logger.LogInformation($"Starting mediator file transfer to object storage: fileName: {file.FileName}");
                    string version = null;
                    string tempPath = $"{Directory.GetCurrentDirectory()}/temp";
                    if (!Directory.Exists(tempPath))
                        Directory.CreateDirectory(tempPath);

                    var filePath = Path.Combine(tempPath, file.FileName);
                    using (var fileStream = new FileStream(filePath, FileMode.OpenOrCreate))
                    {
                        await file.CopyToAsync(fileStream);
                    }
                    SystemSettings.RequestManagerOptions = new RequestManagerOptions() { LoadMediatorsFromDB = true, DbType = _configuration.GetSection("RequestManagerOptions").GetValue<string>("DbType") };
                    version = FileVersionInfo.GetVersionInfo(filePath)?.FileVersion;
                    version = MediatorManagerService.GetFixedVersion(version);
                    Directory.Delete(tempPath, true);


                    using (var fileStream = new MemoryStream())
                    {
                        FileInfo fileInfo = new FileInfo(file.FileName);
                        await file.CopyToAsync(fileStream);
                        var b64 = Convert.ToBase64String(fileStream.ToArray());
                        await objectStorageManagement.SetObjectAsync(
                            _mediatorsSettingOption.MediatorsFilePath,
                            file.FileName,
                            b64,
                            version);

                        _logger.LogInformation($"Mediator file transferred successfully to object storage: fileName: {file.FileName}, version: {version}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in TransferAsync: {ex.Message}");
                _mediatorExceptionFactory.ErrorInTransferMediatorFile(ex);
            }

        }

        public async Task ResetVersionsToDefault()
        {
            _logger.LogInformation($"Starting ResetVersionsToDefault");

            var mediators = await context.Mediators.Include(m => m.ModuleApiSteps).ThenInclude(m => m.ModuleApi)
                .Where(m => !string.IsNullOrEmpty(m.UsingVersion)).ToListAsync();

            _logger.LogInformation($"Found {mediators.Count} mediators with custom versions to reset");

            foreach (var mediator in mediators)
                mediator.UsingVersion = null;

            try
            {
                if (mediators.Count > 0)
                {
                    await context.SaveChangesAsync(true);
                    _logger.LogInformation($"Reset {mediators.Count} mediator versions to default successfully");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
                throw;
            }
            finally
            {
                foreach (var mediator in mediators)
                    if (mediator.ModuleApiSteps != null)
                        foreach (var step in mediator.ModuleApiSteps)
                            await cacheService.RemoveModuleApiAsync(step.ModuleApi.ModuleId, new ModuleApiModel { Id = step.ModuleApi.Id, ApiUrl = step.ModuleApi.ApiUrl });
            }
        }
    }
    class DeserilizedModel
    {
        public List<MediatorCreateModel> mediatorList { get; set; }
        public List<RegexRoll> regexRollList { get; set; }
        public List<RequestEndPoint> endpointList { get; set; }
        public List<MediatorRegexCreateModel> mediatorRegexList { get; set; }
    }
}
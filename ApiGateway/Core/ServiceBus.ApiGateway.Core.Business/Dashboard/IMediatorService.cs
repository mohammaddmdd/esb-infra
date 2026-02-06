using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;
using System;
using Microsoft.AspNetCore.Http;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.Cache;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IMediatorService
    {
        Task<List<Entities.Mediator>> GetMediatorListAsync();
        Task<List<Entities.Mediator>> GetMediatorListWithMediatorTypeAsync(int mediatorType);
        Task<Entities.Mediator> GetMediatorWithDetailsAsync(Guid mediatorId);
        Task<List<MediatorRegex>> GetMediatorRegexListAsync(Guid mediatorId);
        Task UpdateMediatorRegexAsync(Guid mediatorId, MediatorRegexUpdateModel mediatorRegexUpdateModel);
        Task<bool> BulkUpdateRegexEnabledFieldAsync(Guid mediatorId, IEnumerable<Guid> regexIds, bool enabled, CancellationToken cancellationToken = default);
        Task<Entities.Mediator> AddMediatorAsync(MediatorCreateModel mediator);
        Task<Entities.Mediator> StageCreatingMediatorOperationAsync(MediatorCreateModel mediatorCreateModel, RequestEndPoint requestEndPoint);
        Task<Entities.Mediator> UpdateMediatorAsync(string name, Guid id, string attachPath, string @namespace, Guid endpointAddressId, bool reversible, bool timeOutStatus, string zone, int requestTimeout, int mediatorType, string usingVersion);
        Task DeleteMediatorAsync(Guid mediatorId);
        Task DeleteMediatorRegexAsync(Guid mediatorRegexId);
        Task RemoveCacheKeyes(List<MediatorRegex> mediatorRegexes);
        Task<MediatorRegex> AddMediatorRegexAsync(MediatorRegexCreateModel mediatorRegex, bool importedFromFile, bool flushRedis = true);
        Task<MediatorRegex> StageMediatorRegexChangesAsync(MediatorRegexCreateModel mediatorRegexCreateModel,Entities.Mediator mediator,RegexRoll regexRoll,bool importedFromFile);
        Task ImportAsync(string fileString);
        Task<string> DownloadAsync();
        Task TransferAsync(IFormFile file);
        Task ResetVersionsToDefault();
    }
}
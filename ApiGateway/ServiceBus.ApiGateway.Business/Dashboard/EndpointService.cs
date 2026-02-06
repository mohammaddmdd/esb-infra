using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class EndpointService : IEndpointService
    {
        private readonly BaseContext context;
        private readonly IDashboardCacheService cacheService;
        private readonly IMapper mapper;
        private readonly IEndpointExceptionFactory _endpointExceptionFactory;
        private readonly ILogger _logger;

        public EndpointService(BaseContext context,
            IDashboardCacheService cacheService,
            IMapper mapper,
            IEndpointExceptionFactory endpointExceptionFactory,
            ILogger<EndpointService> logger)
        {
            this.context = context;
            this.cacheService = cacheService;
            this.mapper = mapper;
            _logger = logger;
            _endpointExceptionFactory = endpointExceptionFactory;

        }

        public async Task AddEndpointAsync(RequestEndPoint endpoint, bool importedFromFile = false)
        {
            _logger.LogInformation($"Starting AddEndpointAsync. endpoint : {endpoint?.ToSafeJson()}");

            //if (await context.RequestEndPoints.AnyAsync(a => a.Address == endpoint.Address))
            //{
            //    if (!importedFromFile)
            //        throw _endpointExceptionFactory.DuplicateEndpoint(endpoint.Address);
            //    else
            //        return;
            //}
            //else if (await context.RequestEndPoints.AnyAsync(a => a.Id == endpoint.Id))
            //    return;

            if (importedFromFile)
            {
                if (await context.RequestEndPoints.AnyAsync(a => a.Id == endpoint.Id))
                {
                    _logger.LogInformation("Endpoint already exists (imported from file), skipping: Id: {Id}", endpoint?.Id);
                    return;
                }
            }
            else
            {
                if (await context.RequestEndPoints.AnyAsync(a => a.Address == endpoint.Address && a.Id != endpoint.Id))
                {
                    _logger.LogWarning("Duplicate Endpoint Address detected: Address: {Address}", endpoint?.Address);
                    throw _endpointExceptionFactory.DuplicateEndpoint(endpoint.Address);
                }
            }


            endpoint.Address = endpoint.Address.Trim();
            context.RequestEndPoints.Add(endpoint);
            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation("Endpoint added successfully: Id: {Id}, Name: {Name}, Address: {Address}", endpoint.Id, endpoint.Name, endpoint.Address);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding Endpoint: Id: {Id}, Name: {Name}", endpoint?.Id, endpoint?.Name);
                throw;
            }

        }

        public async Task<List<RequestEndPoint>> StageCreationOfEndpointsAsync(
            List<RequestEndPoint> endpoints,
            bool importedFromFile)
        {
            _logger.LogDebug("Starting StageCreationOfEndpointsAsync: Endpoints: {Endpoints}, ImportedFromFile: {ImportedFromFile}",
                endpoints?.ToSafeJson(), importedFromFile);

            if (endpoints == null || !endpoints.Any())
            {
                _logger.LogWarning("No endpoints to stage");
                return new List<RequestEndPoint>();
            }

            if (importedFromFile)
            {
                var existingEndpointIds = await context.RequestEndPoints
                    .Where(e => endpoints.Select(x => x.Id).Contains(e.Id))
                    .Select(e => e.Id)
                    .ToListAsync();

                var newEndpoints = endpoints
                    .Where(e => !existingEndpointIds.Contains(e.Id))
                    .ToList();

                _logger.LogInformation("Staging {Count} new endpoints (imported from file)", newEndpoints.Count);

                foreach (var endpoint in newEndpoints)
                {
                    endpoint.Address = endpoint.Address?.Trim();
                    context.RequestEndPoints.Add(endpoint);
                }

                return newEndpoints;
            }
            else
            {
                var existingAddresses = await context.RequestEndPoints
                    .Where(e => endpoints.Select(x => x.Address).Contains(e.Address))
                    .Select(e => e.Address)
                    .ToListAsync();

                var newEndpoints = endpoints
                    .Where(e => !existingAddresses.Contains(e.Address))
                    .ToList();

                var duplicateInBatch = newEndpoints
                    .GroupBy(e => e.Address)
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .ToList();

                if (duplicateInBatch.Any())
                {
                    _logger.LogWarning("Duplicate addresses found in batch: {Addresses}", string.Join(", ", duplicateInBatch));
                    throw _endpointExceptionFactory.DuplicateEndpoint(
                        $"Duplicate addresses in batch: {string.Join(", ", duplicateInBatch)}");
                }

                _logger.LogInformation("Staging {Count} new endpoints", newEndpoints.Count);

                foreach (var endpoint in newEndpoints)
                {
                    endpoint.Address = endpoint.Address?.Trim();
                    context.RequestEndPoints.Add(endpoint);
                }

                return newEndpoints;
            }
        }

        public async Task<List<RequestEndPoint>> GetEndpointListAsync()
        {
            _logger.LogInformation("Starting GetEndpointListAsync");
            var result =  await context.RequestEndPoints.OrderByDescending(x => x.Name).ToListAsync();

            if (result != null && result.Any())
                _logger.LogInformation($"Fetched {result.Count} items from {nameof(GetEndpointListAsync)}.");

            return result;
        }
        public async Task<RequestEndPoint> GetEndpointWithDetailsAsync(Guid endpointId)
        {
            _logger.LogInformation("Starting GetEndpointWithDetailsAsync: endpointId: {EndpointId}", endpointId);

            var endpoint = await context
                .RequestEndPoints
                .FirstOrDefaultAsync(a => a.Id == endpointId);

            if (endpoint == null)
            {
                _logger.LogWarning("Endpoint not found: endpointId: {EndpointId}", endpointId);
                throw _endpointExceptionFactory.EndpointNotFound(endpointId);
            }

            _logger.LogInformation("Endpoint found: endpointId: {EndpointId}, Name: {Name}, Address: {Address}", endpointId, endpoint.Name, endpoint.Address);
            return endpoint;
        }
        public async Task<RequestEndPoint> UpdateEndpointAsync(string name, Guid id, string address, CommunicationType communicationType,
            bool includeCertificate, string thumbPrint, string certificatePassword, string QueueUsername, string QueuePassword)
        {
            _logger.LogInformation("Starting UpdateEndpointAsync: Id: {Id}, Name: {Name}, Address: {Address}, CommunicationType: {CommunicationType}, IncludeCertificate: {IncludeCertificate}",
                id, name, address, communicationType, includeCertificate);

            var endpoint = await context.RequestEndPoints
                .Include(c => c.Mediators)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (endpoint == null)
            {
                _logger.LogWarning("Endpoint not found for update: Id: {Id}", id);
                throw _endpointExceptionFactory.EndpointNotFound(id);
            }

            _logger.LogInformation("Endpoint found for update: Id: {Id}, CurrentName: {CurrentName}, CurrentAddress: {CurrentAddress}",
                id, endpoint.Name, endpoint.Address);

            if (await context.RequestEndPoints.AnyAsync(a => a.Address == address && a.Id != id))
            {
                _logger.LogWarning("Duplicate Endpoint Address detected during update: Address: {Address}", address);
                throw _endpointExceptionFactory.DuplicateEndpoint(address);
            }

            endpoint.CommunicationType = communicationType;
            endpoint.Name = name;
            endpoint.Address = address.Trim();
            endpoint.ThumbPrint = thumbPrint;
            endpoint.IncludeCertificate = includeCertificate;
            endpoint.CertificatePassword = certificatePassword;
            endpoint.QueueUsername = QueueUsername;
            endpoint.QueuePassword = QueuePassword;
            endpoint.UpdateAt = DateTime.Now;

            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation("Endpoint updated successfully: Id: {Id}, Name: {Name}", id, name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError while updating Endpoint: Id: {Id}", id);
                throw;
            }
            finally
            {
                await RemoveCacheKeyes(endpoint);
            }


            return endpoint;
        }

        private async Task RemoveCacheKeyes(RequestEndPoint endpoint)
        {
            _logger.LogInformation($"Starting RemoveCacheKeyes for Endpoint: endpoint: {endpoint?.ToSafeJson()}");

            //if (endpoint.Mediators.Any())
            //    foreach (var mediator in endpoint.Mediators)
            //        await cacheService.RemoveMediatorAsync(mediator.Id);

            var apiSteps = await context.ModuleApiSteps
              .Include(x => x.ModuleApi)
              .Include(x => x.Mediator)
              .Where(x => x.RequestEndPoint.Id == endpoint.Id && x.ModuleApi != null)
              .ToListAsync();

            if (apiSteps.Count > 0)
            {
                _logger.LogInformation("Removing cache for {Count} ApiSteps associated with Endpoint: Id: {Id}", apiSteps.Count, endpoint?.Id);
                foreach (var step in apiSteps)
                    await cacheService.RemoveModuleApiAsync(step.ModuleApi.ModuleId, new ModuleApiModel { Id = step.ModuleApi.Id, ApiUrl = step.ModuleApi.ApiUrl });
            }
        }

        public async Task DeleteEndpointAsync(Guid endpointId)
        {
            _logger.LogInformation("Starting DeleteEndpointAsync: endpointId: {EndpointId}", endpointId);

            RequestEndPoint endpoint = await context.RequestEndPoints
              .FirstOrDefaultAsync(m => m.Id == endpointId);

            if (endpoint == null)
            {
                _logger.LogWarning("Endpoint not found for deletion: endpointId: {EndpointId}", endpointId);
                throw _endpointExceptionFactory.EndpointNotFound(endpointId);
            }

            _logger.LogInformation("Endpoint found for deletion: endpointId: {EndpointId}, Name: {Name}", endpointId, endpoint.Name);

            context.RequestEndPoints.Remove(endpoint);
            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation("Endpoint deleted successfully: endpointId: {EndpointId}", endpointId);
            }
            catch (DbUpdateException exception)
            {
                _logger.LogError(exception, "Error occurred while deleting Endpoint: endpointId: {EndpointId}", endpointId);
                throw _endpointExceptionFactory.InvalidEndpointDelete(endpoint.Name, endpointId);
            }

            //await cacheService.RemoveEndpoinAsync(endpointId);
        }

        public async Task DeleteCertificateAsync(Guid endpointId)
        {
            _logger.LogInformation("Starting DeleteCertificateAsync: endpointId: {EndpointId}", endpointId);

            RequestEndPoint endPoint = await context.RequestEndPoints
              .FirstOrDefaultAsync(m => m.Id == endpointId);

            if (endPoint == null)
            {
                _logger.LogWarning("Endpoint not found for certificate deletion: endpointId: {EndpointId}", endpointId);
                throw _endpointExceptionFactory.EndpointNotFound(endpointId);
            }

            _logger.LogInformation("Endpoint found for certificate deletion: endpointId: {EndpointId}, Name: {Name}", endpointId, endPoint.Name);

            endPoint.Certificate = null;
            endPoint.IncludeCertificate = false;
            endPoint.CertificatePassword = null;

            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation("Certificate deleted successfully for Endpoint: endpointId: {EndpointId}", endpointId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError while deleting certificate: endpointId: {EndpointId}", endpointId);
                throw;
            }
            finally
            {
                await RemoveCacheKeyes(endPoint);
            }
        }

        public async Task<GetCertificateModel> GetCertificate(Guid endpointId)
        {
            _logger.LogInformation("Starting GetCertificate: endpointId: {EndpointId}", endpointId);

            RequestEndPoint endPoint = await context.RequestEndPoints.Where(m => m.Id == endpointId).FirstOrDefaultAsync();
            if (endPoint == null)
            {
                _logger.LogWarning("Endpoint not found for certificate retrieval: endpointId: {EndpointId}", endpointId);
                throw _endpointExceptionFactory.EndpointNotFound(endpointId);
            }

            _logger.LogInformation("Certificate retrieved: endpointId: {EndpointId}, HasCertificate: {HasCertificate}",
                endpointId, endPoint.Certificate?.Length > 0);

            GetCertificateModel getCertificateModel = new GetCertificateModel()
            {
                Certificate = endPoint.Certificate,
            };

            return getCertificateModel;
        }

        public async Task UploadCertificateAsync(Guid endpointId, byte[] certificate)
        {
            _logger.LogInformation("Starting UploadCertificateAsync: endpointId: {EndpointId}, CertificateSize: {Size}",
                endpointId, certificate?.Length ?? 0);

            RequestEndPoint endPoint =
                await context.RequestEndPoints.FirstOrDefaultAsync(m => m.Id == endpointId);
            if (endPoint == null)
            {
                _logger.LogWarning("Endpoint not found for certificate upload: endpointId: {EndpointId}", endpointId);
                throw _endpointExceptionFactory.EndpointNotFound(endpointId);
            }

            _logger.LogInformation("Endpoint found for certificate upload: endpointId: {EndpointId}, Name: {Name}", endpointId, endPoint.Name);

            endPoint.Certificate = certificate;
            endPoint.IncludeCertificate = true;

            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation("Certificate uploaded successfully: endpointId: {EndpointId}", endpointId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while uploading certificate: endpointId: {EndpointId}", endpointId);
                throw;
            }

        }
    }
}
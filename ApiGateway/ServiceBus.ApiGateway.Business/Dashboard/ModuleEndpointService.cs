using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class ModuleEndpointService : IModuleEndpointService
    {
        private readonly BaseContext context;
        private readonly IMapper mapper;
        private readonly IDashboardCacheService cacheService;
        private readonly IModuleEndpointExceptionFactory _moduleEndpointExceptionFactory;
        private readonly ISubscriptionService _subscriptionService;
        private readonly ILogger<ModuleEndpointService> _logger;

        public ModuleEndpointService(
            BaseContext context,
            IMapper mapper,
            IDashboardCacheService cacheService,
            IModuleEndpointExceptionFactory moduleEndpointExceptionFactory,
            ISubscriptionService subscriptionService,
            ILogger<ModuleEndpointService> logger)
        {
            this.context = context;
            this.mapper = mapper;
            this.cacheService = cacheService;
            _moduleEndpointExceptionFactory = moduleEndpointExceptionFactory;
            _subscriptionService = subscriptionService;
            _logger = logger;
        }

        public async Task DeleteModuleEndpointAsync(int moduleEndpointId)
        {
            _logger.LogInformation($"Starting DeleteModuleEndpointAsync: moduleEndpointId: {moduleEndpointId}");

            ModuleEndPoint moduleEndPoint = await context.ModuleEndPoints
                .FirstOrDefaultAsync(m => m.Id == moduleEndpointId);
            if (moduleEndPoint == null)
                throw _moduleEndpointExceptionFactory.ModuleEndpointNotFound(moduleEndpointId);

            _logger.LogInformation($"ModuleEndpoint found and fetched for deletation: moduleEndPoint : {moduleEndPoint.ToSafeJson()}");

            if (await context.SubscriptionEndpoints.AnyAsync(s => s.ModuleEndPointId == moduleEndpointId))
                throw _moduleEndpointExceptionFactory.InvalidModuleEndpointDelete(moduleEndpointId);

            context.ModuleEndPoints.Remove(moduleEndPoint);

            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"ModuleEndpoint deleted successfully: moduleEndpointId: {moduleEndpointId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
                throw;
            }
            finally
            {
                await cacheService.RemoveModuleApiAsync(moduleEndPoint.ModuleId);
                await _subscriptionService.RemoveCashByEndpointId(moduleEndpointId);
                await _subscriptionService.RemoveCashEndpointByModuleId(moduleEndPoint.ModuleId);

            }

        }

        public async Task<GetCertificateModel> GetCertificate(int moduleEndpointId)
        {
            _logger.LogInformation($"Starting GetCertificate: moduleEndpointId: {moduleEndpointId}");

            ModuleEndPoint moduleEndPoint = await context.ModuleEndPoints.Where(m => m.Id == moduleEndpointId).FirstOrDefaultAsync();
            if (moduleEndPoint == null)
            {
                throw _moduleEndpointExceptionFactory.ModuleEndpointNotFound(moduleEndpointId);
            }

            _logger.LogInformation($"Certificate fetched successfully: moduleEndPoint : {moduleEndPoint.ToSafeJson()}");
            GetCertificateModel getCertificateModel = new GetCertificateModel()
            {
                Certificate = moduleEndPoint.Certificate,
                ContentType = moduleEndPoint.ContentType
            };

            return getCertificateModel;
        }

        public async Task UploadCertificateAsync(int moduleEndpointId, byte[] certificate, string contentType)
        {
            _logger.LogInformation($"Starting UploadCertificateAsync: moduleEndpointId: {moduleEndpointId}, contentType: {contentType}");

            ModuleEndPoint moduleEndPoint =
                await context.ModuleEndPoints.FirstOrDefaultAsync(m => m.Id == moduleEndpointId);
            if (moduleEndPoint == null)
            {
                throw _moduleEndpointExceptionFactory.ModuleEndpointNotFound(moduleEndpointId);
            }

            _logger.LogInformation($"ModuleEndpoint found: moduleEndPoint : {moduleEndPoint.ToSafeJson()}");

            moduleEndPoint.Certificate = certificate;
            moduleEndPoint.ContentType = contentType;

            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"Certificate uploaded successfully: moduleEndpointId: {moduleEndpointId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
                throw;
            }
            finally
            {
                await cacheService.RemoveModuleApiAsync(moduleEndPoint.ModuleId);
                await _subscriptionService.RemoveCashByEndpointId(moduleEndpointId);
                await _subscriptionService.RemoveCashEndpointByModuleId(moduleEndPoint.ModuleId);

            }
        }

        public async Task UpdateModuleEndpointAsync(int moduleEndpointId, ModuleEndpointUpdateModel moduleEndpointUpdateModel)
        {
            _logger.LogInformation($"Starting UpdateModuleEndpointAsync: moduleEndpointId: {moduleEndpointId}, moduleEndpointUpdateModel: {moduleEndpointUpdateModel?.ToSafeJson()}");

            ModuleEndPoint moduleEndPoint =
                await context.ModuleEndPoints.FirstOrDefaultAsync(m => m.Id == moduleEndpointId);
            if (moduleEndPoint == null)
                throw _moduleEndpointExceptionFactory.ModuleEndpointNotFound(moduleEndpointId);

            _logger.LogInformation($"ModuleEndpoint found: moduleEndPoint : {moduleEndPoint.ToSafeJson()}");


            if (!Uri.TryCreate(moduleEndpointUpdateModel.Url, UriKind.Absolute, out _))
                throw _moduleEndpointExceptionFactory.InvalidUrl();


            if (await context.ModuleEndPoints.AnyAsync(
                m => m.Url.Trim().ToLower() == moduleEndpointUpdateModel.Url.Trim().ToLower()
                && m.ModuleId == moduleEndPoint.ModuleId
                && m.Id != moduleEndpointId))
                throw _moduleEndpointExceptionFactory.DuplicateModuleEndpointUrl(moduleEndpointUpdateModel.Url);


            moduleEndPoint.Url = moduleEndpointUpdateModel.Url;
            if (moduleEndpointUpdateModel.IsCertificateDeleted)
            {
                moduleEndPoint.Certificate = null;
                moduleEndPoint.ContentType = null;
            }
            moduleEndPoint.SSLPolicy = moduleEndpointUpdateModel.SSLPolicy;


            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"ModuleEndpoint updated successfully: moduleEndpointId: {moduleEndpointId}, newUrl: {moduleEndpointUpdateModel.Url}, certificateDeleted: {moduleEndpointUpdateModel.IsCertificateDeleted}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
                throw;
            }
            finally
            {
                await cacheService.RemoveModuleApiAsync(moduleEndPoint.ModuleId);
                await _subscriptionService.RemoveCashByEndpointId(moduleEndpointId);
                await _subscriptionService.RemoveCashEndpointByModuleId(moduleEndPoint.ModuleId);

            }


        }
    }
}

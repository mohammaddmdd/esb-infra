using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleEndPoints.Command;
using ServiceBus.Dashboard.Api.Resources;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.Feature.ModuleEndPoints
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ModuleEndpointsController: ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IModuleEndpointService moduleEndPointService;
        private readonly IStringLocalizer stringLocalizer;
        private readonly ILogger<ModuleEndpointsController> logger;
        private readonly IModuleEndpointExceptionFactory _moduleEndpointExceptionFactory;

        public ModuleEndpointsController
            (
            IModuleEndpointService moduleEndPointService, 
            IMapper mapper, 
            IStringLocalizer<SharedResource> stringLocalizer, 
            ILogger<ModuleEndpointsController> logger,
            IModuleEndpointExceptionFactory moduleEndpointExceptionFactory
            )
        {
            this.moduleEndPointService = moduleEndPointService;
            this.mapper = mapper;
            this.stringLocalizer = stringLocalizer;
            this.logger = logger;
            _moduleEndpointExceptionFactory = moduleEndpointExceptionFactory;
        }

        [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
        [HttpGet("{moduleEndpointId}/DownloadCertificate")]
        public async Task<FileResult> DownloadCertificate([FromRoute]int moduleEndpointId)
        {
            GetCertificateModel certificateModel = await moduleEndPointService.GetCertificate(moduleEndpointId);
            if (certificateModel.Certificate?.Length > 0 && !string.IsNullOrWhiteSpace(certificateModel.ContentType))
            {
                return File(certificateModel.Certificate, certificateModel.ContentType);
            }
            else
            {
                throw _moduleEndpointExceptionFactory.CertificateFileIsNotValid();
            }
        }

        [HttpDelete("{moduleEndpointId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task DeleteModuleEndpoint([FromRoute] int moduleEndpointId)
        {
            await moduleEndPointService.DeleteModuleEndpointAsync(moduleEndpointId);
            logger.DeleteModuleEndpoint(moduleEndpointId);
        }

        [HttpPut("{moduleEndpointId}/uploadCertificate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task UploadCertificate([FromRoute] int moduleEndpointId, [FromForm] UploadCertificateCommand command)
        {
            byte[] certificate = null;
            using (var memoryStream = new System.IO.MemoryStream())

            {
                command.certificate.CopyTo(memoryStream);
                certificate = memoryStream.ToArray();
            }
            await moduleEndPointService.UploadCertificateAsync(moduleEndpointId, certificate, command.certificate.ContentType);
        }


        [HttpPut("{moduleEndpointId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task UpdateModuleEndpoints([FromBody] UpdateModuleEndpointCommand command, [FromRoute] int moduleEndpointId)
        {
            var moduleEndpointUpdateModel = mapper.Map<ModuleEndpointUpdateModel>(command);
            await moduleEndPointService.UpdateModuleEndpointAsync(moduleEndpointId, moduleEndpointUpdateModel);
            logger.UpdateModuleEndpoint(moduleEndpointId);
            logger.UpdatedModuleEndpointInfo(moduleEndpointUpdateModel);
        }
    }
}

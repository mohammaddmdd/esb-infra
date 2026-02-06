using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.Dashboard.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.Dashboard.Api.SharedModel.Feature.EndPoints.Models;
using System;
using ServiceBus.Dashboard.Api.SharedModel.Feature.EndPoints.Command;
using ServiceBus.ApiGateway.Business.Dashboard;
using ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleEndPoints.Command;
using ServiceBus.ApiGateway.Core.Business;

namespace ServiceBus.Dashboard.Api.Feature.EndPoints
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EndpointsController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IEndpointService endpointService;
        private readonly ILogger<EndpointsController> logger;
        private readonly IEndpointExceptionFactory _endpointExceptionFactory;
        private readonly ConectionStringDecoderEncoderDecoder _decoder;

        public EndpointsController(
            IEndpointService endpointService,
            IMapper mapper,
            ILogger<EndpointsController> logger,
            IEndpointExceptionFactory endpointExceptionFactory,
             ConectionStringDecoderEncoderDecoder decoder)
        {
            this.endpointService = endpointService;
            this.mapper = mapper;
            this.logger = logger;
            _endpointExceptionFactory = endpointExceptionFactory;
            _decoder = decoder;
        }

        [ProducesResponseType(typeof(IEnumerable<EndpointDTO>), StatusCodes.Status200OK)]
        [HttpGet]

        public async Task<IEnumerable<EndpointDTO>> GetEndpoints()
        {
            List<RequestEndPoint> endpoints = await endpointService.GetEndpointListAsync();
            return mapper.Map<IEnumerable<EndpointDTO>>(endpoints);
        }

        [ProducesResponseType(typeof(EndpointDTO), StatusCodes.Status200OK)]
        [HttpGet("{endpointId}")]

        public async Task<EndpointDTO> GetEndpoint([FromRoute] Guid EndpointId)
        {
            RequestEndPoint endpoint = await endpointService.GetEndpointWithDetailsAsync(EndpointId);
            return mapper.Map<EndpointDTO>(endpoint);
        }

        [HttpPost]
        [ProducesResponseType(typeof(EndpointDTO), StatusCodes.Status200OK)]

        public async Task<EndpointDTO> AddEndpoint([FromBody] CreateEndpointCommand command)
        {
            RequestEndPoint endpoint = mapper.Map<RequestEndPoint>(command);
            await endpointService.AddEndpointAsync(endpoint, false);
            return mapper.Map<EndpointDTO>(endpoint);
        }


        [HttpPut]
        [ProducesResponseType(typeof(EndpointDTO), StatusCodes.Status200OK)]

        public async Task<EndpointDTO> UpdateEndpoint([FromBody] UpdateEndpointCommand command)
        {
            RequestEndPoint endpoint = await endpointService.UpdateEndpointAsync(command.Name, command.Guid, command.Address.Trim(' '), command.CommunicationType , 
                command.IncludeCertificate, command.ThumbPrint, _decoder.EncodePassword(command.CertificatePassword, ApiGateway.Core.Business.Constants.CertificateKey) , 
                command.QueueUsername , command.QueuePassword);
            return mapper.Map<EndpointDTO>(endpoint);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{endpointId}")]

        public async Task DeleteEndpoint([FromRoute] Guid endpointId)
        {
            await endpointService.DeleteEndpointAsync(endpointId);
        }

        [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
        [HttpGet("{endpointId}/DownloadCertificate")]
        public async Task<FileResult> DownloadCertificate([FromRoute] Guid endpointId)
        {
            GetCertificateModel certificateModel = await endpointService.GetCertificate(endpointId);
            if (certificateModel.Certificate?.Length > 0)
            {
                return File(certificateModel.Certificate, "application/x-x509-ca-cert");
            }
            else
            {
                throw _endpointExceptionFactory.CertificateFileIsNotValid();
            }
        }

        [HttpPut("{endpointId}/uploadCertificate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task UploadCertificate([FromRoute] Guid endpointId, [FromForm] UploadCertificateCommand command)
        {
            byte[] certificate = null;
            using (var memoryStream = new MemoryStream())

            {
                command.certificate.CopyTo(memoryStream);
                certificate = memoryStream.ToArray();
            }
            await endpointService.UploadCertificateAsync(endpointId, certificate);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{endpointId}/DeleteCertificate")]

        public async Task DeleteCertificate([FromRoute] Guid endpointId)
        {
            await endpointService.DeleteCertificateAsync(endpointId);
        }
    }
}
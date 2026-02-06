using AutoMapper;
using Microsoft.AspNetCore.Authorization;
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
using System.Text;
using System.ComponentModel;
using Newtonsoft.Json;
using System;
using ServiceBus.Dashboard.Core.Business.Services;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Dashboard.Feature.Deployment;
using ServiceBus.Dashboard.Api.Helpers;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BulkUpdateEnabledField;
using ServiceBus.ApiGateway.Business.Dashboard;

namespace ServiceBus.Dashboard.Api.Feature.Modules
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ModulesController : DashboardApiController
    {
        private readonly IMapper mapper;
        private readonly IModuleService moduleService;
        private readonly ILogger<ModulesController> logger;
        private readonly IModuleExceptionFactory _moduleExceptionFactory;
        private readonly WsdlSettingOptions _wsdlSettingOptions;

        public ModulesController(
            IModuleService moduleService,
            IMapper mapper,
            ILogger<ModulesController> logger,
            WsdlSettingOptions wsdlSettingOptions,
            IModuleExceptionFactory moduleExceptionFactory,
            IHttpContextAccessor httpContextAccessor,
            IRoleService roleService,
            ICurrentUser currentUser,
            DeploymentOption deploymentOption) : base(logger, httpContextAccessor, roleService, currentUser, deploymentOption)
        {
            this.moduleService = moduleService;
            this.mapper = mapper;
            this.logger = logger;
            _wsdlSettingOptions = wsdlSettingOptions;
            _moduleExceptionFactory = moduleExceptionFactory;
        }

        [ProducesResponseType(typeof(IEnumerable<ModuleDTO>), StatusCodes.Status200OK)]
        [HttpGet]
        [DisplayName("لیست ماژول ها")]
        public async Task<IEnumerable<ModuleDTO>> GetModules([FromHeader] string dashboardVersion)
        {
            CheckUsingDashboardV2(dashboardVersion);

            List<Module> modules = await moduleService.GetModuleListAsync();

            return mapper.Map<IEnumerable<ModuleDTO>>(modules);
        }

        [ProducesResponseType(typeof(ModuleDTO), StatusCodes.Status200OK)]
        [HttpGet("{moduleId}")]
        [DisplayName("گرفتن ماژول")]

        public async Task<ModuleDTO> GetModule([FromRoute] int moduleId)
        {
            Module module = await moduleService.GetModuleWithDetailsAsync(moduleId);

            return mapper.Map<ModuleDTO>(module);
        }

        [HttpPut("BulkUpdateModulesEnabledField")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]

        public async Task<bool> BulkUpdateModulesEnabledField([FromBody] BulkUpdateEnabledFieldCommand<int> command, CancellationToken cancellationToken)
        {
            return await moduleService.BulkUpdateModuleEnabledAsync(command.Ids, command.Enabled, cancellationToken);
        }

        [HttpPut("{moduleId}/BulkUpdateModuleApisEnabledField")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> BulkUpdateModuleApisEnabledField([FromRoute] int moduleId, [FromBody] BulkUpdateEnabledFieldCommand<int> command, CancellationToken cancellationToken)
        {
            return await moduleService.BulkUpdateModuleApisEnabledAsync(moduleId, command.Ids, command.Enabled, cancellationToken);
        }

        [ProducesResponseType(typeof(IEnumerable<ModuleApiDTO>), StatusCodes.Status200OK)]
        [HttpGet("{moduleId}/apis")]
        public async Task<IEnumerable<ModuleApiDTO>> GetModuleApis([FromRoute] int moduleId, [FromHeader] string dashboardVersion)
        {
            CheckUsingDashboardV2(dashboardVersion);

            List<ModuleApi> moduleApis = await moduleService.GetModuleApiListAsync(moduleId);

            return mapper.Map<IEnumerable<ModuleApiDTO>>(moduleApis);

        }

        [ProducesResponseType(typeof(IEnumerable<ModuleApiDTO>), StatusCodes.Status200OK)]
        [HttpGet("{mediatorName}/mediatorApis")]
        public async Task<IEnumerable<ModuleApiDTO>> GetModuleApisMediator([FromRoute] string mediatorName)
        {
            List<ModuleApi> moduleApis = await moduleService.GetModuleApiListAsync(mediatorName);

            return mapper.Map<IEnumerable<ModuleApiDTO>>(moduleApis);
        }

        [ProducesResponseType(typeof(IEnumerable<ModuleApiDTO>), StatusCodes.Status200OK)]
        [HttpGet("ModuleApis")]
        public async Task<IEnumerable<ModuleApiDTO>> GetAllModuleApis()
        {
            List<ModuleApi> moduleApis = await moduleService.GetModuleApiListAsync();

            return mapper.Map<IEnumerable<ModuleApiDTO>>(moduleApis);
        }


        [ProducesResponseType(typeof(IEnumerable<ModuleEndpointDTO>), StatusCodes.Status200OK)]
        [HttpGet("{moduleId}/endpoints")]
        public async Task<IEnumerable<ModuleEndpointDTO>> GetModuleEndpoints([FromRoute] int moduleId)
        {
            List<ModuleEndpointGetModel> moduleEndpoints = await moduleService.GetModuleEndPointListAsync(moduleId);
            return mapper.Map<IEnumerable<ModuleEndpointDTO>>(moduleEndpoints);
        }

        [HttpPost("{moduleId}/endpoints")]
        [ProducesResponseType(typeof(ModuleEndpointDTO), StatusCodes.Status200OK)]
        public async Task<ModuleEndpointDTO> AddModuleEndpoint([FromBody] CreateModuleEndpointCommand command, [FromRoute] int moduleId)
        {
            ModuleEndPoint moduleEndPoint = mapper.Map<ModuleEndPoint>(command);
            moduleEndPoint.ModuleId = moduleId;
            await moduleService.AddModuleEndpointAsync(moduleEndPoint);
            logger.AddModuleEndpoint(moduleId);
            logger.AddedModuleEndpointInfo(moduleEndPoint);
            return mapper.Map<ModuleEndpointDTO>(moduleEndPoint);
        }

        [ProducesResponseType(typeof(ModuleHeaderDTO), StatusCodes.Status200OK)]
        [HttpPost("headers/{headerType}")]
        public async Task<ModuleHeaderDTO> GetModuleHeaders([FromBody] HeaderIdsModel ids, [FromRoute] HeaderType headerType)
        {
            List<Header> headers = await moduleService.GetModuleHeadersAsync(ids);

            if (headerType == HeaderType.Output)
                return new ModuleHeaderDTO
                {
                    Transform = mapper.Map<List<TransformHeaderDTO>>(
                        headers.OfType<TransformHeader>().Where(h => h.HeaderType == HeaderType.Output))
                };
            else
                return new ModuleHeaderDTO
                {
                    Static = mapper.Map<List<StaticHeaderDTO>>(
                        headers.OfType<StaticHeader>()),
                    System = mapper.Map<List<SystemHeaderDTO>>(
                        headers.OfType<SystemHeader>()),
                    Transform = mapper.Map<List<TransformHeaderDTO>>(
                        headers.OfType<TransformHeader>().Where(h => h.HeaderType == HeaderType.Input))
                };
        }

        [ProducesResponseType(typeof(ModuleHeaderDTO), StatusCodes.Status200OK)]
        [HttpPost("headers/all")]
        public async Task<ModuleHeaderDTO> GetAllModuleHeaders([FromBody] HeaderIdsModel ids)
        {
            List<Header> headers = await moduleService.GetModuleHeadersAsync(ids);
            var data = new ModuleHeaderDTO();

            data.Transform.AddRange(mapper.Map<List<TransformHeaderDTO>>(
                        headers.OfType<TransformHeader>().Where(h => h.HeaderType == HeaderType.Output)));

            data.Transform.AddRange(mapper.Map<List<TransformHeaderDTO>>(
                        headers.OfType<TransformHeader>().Where(h => h.HeaderType == HeaderType.Input)));

            data.Static.AddRange(mapper.Map<List<StaticHeaderDTO>>(
                       headers.OfType<StaticHeader>()));

            data.System.AddRange(mapper.Map<List<SystemHeaderDTO>>(
                        headers.OfType<SystemHeader>()));

            return data;
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpPost("Headers")]
        public async Task UpdateModuleHeaders([FromBody] UpdateModuleHeadersCommand command)
        {
            var staticHeaders = mapper.Map<IEnumerable<StaticHeaderUpdateModel>>(command.Static);
            var transformHeaders = mapper.Map<IEnumerable<TransformHeaderUpdateModel>>(command.Transform);
            var systemHeaders = mapper.Map<IEnumerable<SystemHeaderUpdateModel>>(command.System);
            await moduleService.UpdateModuleHeadersAsync(command.Ids, staticHeaders, transformHeaders, systemHeaders);
            logger.UpdateModuleHeader(command.Ids.ModuleId);
            logger.UpdatedModuleHeaderInfo(staticHeaders, transformHeaders, systemHeaders);
        }

        [HttpPut("Headers/BulkUpdateEnabledField")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]

        public async Task<bool> BulkUpdateHeadersEnabledField([FromBody] BulkUpdateHeadersEnabledFieldCommand command, CancellationToken cancellationToken)
        {
            return await moduleService.BulkUpdateHeadersEnabledFieldAsync(command.OwnerIds, command.StaticHeadersIds, command.TransformHeadersIds, command.SystemHeadersIds, command.Enabled, cancellationToken);
        }

        [HttpPost]
        [ProducesResponseType(typeof(ModuleDTO), StatusCodes.Status200OK)]
        public async Task<ModuleDTO> AddModule([FromBody] CreateModuleCommand command)
        {
            Module module = mapper.Map<Module>(command);
            await moduleService.AddModuleAsync(module);
            logger.AddModule(module.Id);
            logger.AddedModuleInfo(module);

            return mapper.Map<ModuleDTO>(module);
        }

        [HttpPut]
        [ProducesResponseType(typeof(ModuleDTO), StatusCodes.Status200OK)]
        public async Task<ModuleDTO> UpdateModule([FromBody] UpdateModuleCommand command)
        {
            Module module = await moduleService.UpdateModuleAsync(command.Id,
                 command.Name.Trim(' '),
                 command.ModuleSection.Trim(' '),
                 command.SoapTargetNamespace,
                 command.ModuleType,
                 command.IsEnabled,
                 command.AuthenticationSchema,
                 command.ESBConnectionType,
                 command.BufferBigSizeReq);

            logger.UpdateModule(module.Id);
            logger.UpdatedModuleInfo(module);

            return mapper.Map<ModuleDTO>(module);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{moduleId}")]
        public async Task DeleteModule([FromRoute] int moduleId)
        {
            await moduleService.DeleteModuleAsync(moduleId);
            logger.DeleteModule(moduleId);
        }

        [HttpPut("{moduleId}/apis")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IEnumerable<ModuleApiDTO>> UpdateModuleApis([FromBody] List<UpdateModuleApiCommand> updateModuleApis, [FromRoute] int moduleId)
        {
            foreach (var item in updateModuleApis.Where(s => s.EntityStatus != EntityStatus.Unchanged))
            {
                if (item.SendAckBeforeProcessUI == 1)
                    item.SendAckBeforeProcess = true;
                else if (item.SendAckBeforeProcessUI == 0)
                    item.SendAckBeforeProcess = false;
                else
                    item.SendAckBeforeProcess = null;

                if (item.BufferBigSizeReqUI == 1)
                    item.BufferBigSizeReq = true;
                else if (item.BufferBigSizeReqUI == 0)
                    item.BufferBigSizeReq = false;
                else
                    item.BufferBigSizeReq = null;

            }

            var moduleApiUpdateModels = mapper.Map<List<ModuleApiUpdateModel>>(updateModuleApis);
            await moduleService.UpdateModuleApisAsync(moduleId, moduleApiUpdateModels);
            logger.UpdateModuleApi(moduleId);
            logger.UpdatedModuleApiInfo(moduleApiUpdateModels);

            List<ModuleApi> moduleApis = await moduleService.GetModuleApiListAsync(moduleId);
            return mapper.Map<IEnumerable<ModuleApiDTO>>(moduleApis);
        }

        [HttpPost("{moduleId}/importSwaggerUrl")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<List<ModuleApiCompareDTO>> ImportSwaggerUrl([FromBody] SwaggrUrlCommand swaggerJsonUrl, [FromRoute] int moduleId)
        {
            string swaggerJson = string.Empty;
            using (HttpClient httpClient = new HttpClient())
            {
                using (HttpResponseMessage response = await httpClient.GetAsync(swaggerJsonUrl.Url))
                {
                    swaggerJson = await response.Content.ReadAsStringAsync();
                }
            }
            List<SwaggerActionComaper> importResult = await moduleService.ImportSwaggerAsync(moduleId, swaggerJson);
            List<ModuleApiCompareDTO> moduleApiCompares = mapper.Map<List<ModuleApiCompareDTO>>(importResult);
            return moduleApiCompares;
        }

        [HttpPost("{moduleId}/importSwaggerFile")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<List<ModuleApiCompareDTO>> ImportSwaggerFile([FromRoute] int moduleId, [FromForm] ImportFileCommand command)
        {
            List<ModuleApiCompareDTO> moduleApiCompares = new List<ModuleApiCompareDTO>();
            string swaggerJson = string.Empty;
            using (StreamReader streamReader = new StreamReader(command.file.OpenReadStream()))
            {
                swaggerJson = await streamReader.ReadToEndAsync();
            }

            List<SwaggerActionComaper> importResult = await moduleService.ImportSwaggerAsync(moduleId, swaggerJson);
            moduleApiCompares = mapper.Map<List<ModuleApiCompareDTO>>(importResult);
            return moduleApiCompares;
        }

        [HttpPost("{moduleId}/importWsdlUrl")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<List<ModuleApiCompareDTO>> ImportWsdlUrl([FromBody] WsdlUrlCommand wsdlUrl, [FromRoute] int moduleId)
        {
            string wsdlString = string.Empty;
            using (HttpClient httpClient = new HttpClient())
            {
                using (HttpResponseMessage response = await httpClient.GetAsync(wsdlUrl.Url))
                {
                    wsdlString = await response.Content.ReadAsStringAsync();
                }

            }
            List<WsdlActionComaper> importResult = await moduleService.ImportWsdlAsync(moduleId, wsdlString);
            List<ModuleApiCompareDTO> moduleApiCompares = mapper.Map<List<ModuleApiCompareDTO>>(importResult);
            return moduleApiCompares;
        }

        [HttpPost("{moduleId}/importWsdlFile")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<List<ModuleApiCompareDTO>> ImportWsdlFile([FromRoute] int moduleId, [FromForm] ImportFileCommand command)
        {
            List<ModuleApiCompareDTO> moduleApiCompares = new List<ModuleApiCompareDTO>();
            string wsdlString = string.Empty;
            using (StreamReader streamReader = new StreamReader(command.file.OpenReadStream()))
            {
                wsdlString = await streamReader.ReadToEndAsync();
            }
            List<WsdlActionComaper> importResult = await moduleService.ImportWsdlAsync(moduleId, wsdlString);
            moduleApiCompares = mapper.Map<List<ModuleApiCompareDTO>>(importResult);
            return moduleApiCompares;
        }

        [HttpPut("{moduleId}/confirmActionCompare")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task ConfirmActionCompare([FromRoute] int moduleId, [FromBody] List<ConfirmActionCompareCommand> actionCompares)
        {
            List<ConfirmActionCompare> confirmActionCompares = mapper.Map<List<ConfirmActionCompare>>(actionCompares);
            await moduleService.ConfirmActionCompareAsync(moduleId, confirmActionCompares);
            logger.ConfirmActionCompare(moduleId);
            logger.ConfirmActionCompareInfo(confirmActionCompares);
        }

        [HttpPut("{moduleId}/saveWsdlUrl")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task SaveWsdlUrl([FromRoute] int moduleId, [FromBody] WsdlUrlCommand wsdlUrl)
        {
            await moduleService.SaveWsdlAsync(moduleId, wsdlUrl.Url);
        }

        [HttpPut("{moduleId}/saveWsdlFile")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task SaveWsdlFile([FromRoute] int moduleId, [FromForm] ImportFileCommand command)
        {
            await moduleService.SaveWsdlAsync(moduleId, command.file.OpenReadStream());
        }

        [HttpDelete("{moduleId}/wsdl")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task DeleteWsdl([FromRoute] int moduleId)
        {
            await moduleService.DeleteWsdlAsync(moduleId);
        }

        [HttpGet("{moduleId}/downloadWsdl")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<FileResult> DownloadWsdl([FromRoute] int moduleId)
        {
            MemoryStream memoryStream = await moduleService.DownloadWsdlAsync(moduleId);
            return File(memoryStream, "text/plain");
        }

        [HttpPost("{moduleId}/importApis")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IEnumerable<string>> ImportApis([FromRoute] int moduleId, [FromForm] ImportFileCommand command)
        {
            var moduleApiCreateModels = JsonConvert.DeserializeObject<List<ModuleApiCreateModel>>(command.apiModules);
            //command.isClone
            string fileString = string.Empty;
            using (StreamReader streamReader = new StreamReader(command.file.OpenReadStream()))
            {
                fileString = await streamReader.ReadToEndAsync();
            }
            return await moduleService.ImportApisAsync(fileString, moduleApiCreateModels, moduleId, command.isClone);
        }

        [HttpPost("{moduleId}/importApis/v2")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IEnumerable<string>> ImportApisV2([FromRoute] int moduleId, [FromBody] ImportTextCommand command)
        {
            var moduleApiCreateModels = JsonConvert.DeserializeObject<List<ModuleApiCreateModel>>(command.apiModules);

            return await moduleService.ImportApisAsync(command.fileContent, moduleApiCreateModels, moduleId, command.isClone);
        }

        [HttpPost("{moduleId}/importApisFromText")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IEnumerable<string>> ImportApisFromText([FromRoute] int moduleId, [FromBody] ImportTextCommand command)
        {
            var moduleApiCreateModels = JsonConvert.DeserializeObject<List<ModuleApiCreateModel>>(command.apiModules);
            //command.isClone
            return await moduleService.ImportApisAsync(command.fileContent, moduleApiCreateModels, moduleId, command.isClone);
        }

        [HttpPost("{moduleId}/getApiListFromFile")]
        [ProducesResponseType(typeof(IEnumerable<ModuleApiCreateModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<ModuleApiCreateModel>> GetApiListFromFile([FromRoute] int moduleId, [FromForm] ImportFileCommand command)
        {
            string fileString = string.Empty;
            using (StreamReader streamReader = new StreamReader(command.file.OpenReadStream()))
            {
                fileString = await streamReader.ReadToEndAsync();
            }
            List<ModuleApiCreateModel> moduleApis = moduleService.GetApiListFromFile(fileString);
            return mapper.Map<IEnumerable<ModuleApiCreateModel>>(moduleApis);
        }

        [HttpPost("{moduleId}/getApiListFromText")]
        [ProducesResponseType(typeof(IEnumerable<ModuleApiCreateModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<ModuleApiCreateModel>> GetApiListFromText([FromRoute] int moduleId, [FromBody] ImportTextCommand command)
        {
            List<ModuleApiCreateModel> moduleApis = moduleService.GetApiListFromFile(command.fileContent);
            return mapper.Map<IEnumerable<ModuleApiCreateModel>>(moduleApis);
        }

        [HttpGet("{moduleId}/downloadApisFile")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<FileResult> DownloadFile([FromRoute] int moduleId)
        {
            string result = await moduleService.DownloadApiListAsync(moduleId);
            var byteArray = Encoding.UTF8.GetBytes(result);
            var stream = new MemoryStream(byteArray);
            stream.Position = 0;
            return File(stream, "text/plain");
        }

        [HttpGet("{moduleId}/GetFullModuleApi/{moduleApiId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<object> GetFullModuleApi([FromRoute] int moduleId, [FromRoute] int moduleApiId)
        {
            var result = await moduleService.GetFullModuleApi(moduleId, moduleApiId);
            return result;
        }

        [HttpPost("{moduleId}/DownloadApiStep/{moduleApiId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<FileResult> DownloadApiStep([FromRoute] int moduleId, [FromRoute] int moduleApiId, [FromBody] List<Guid> apiStepList)
        {
            var result = await moduleService.DownloadApiListAsync(moduleId, moduleApiId, apiStepList);
            var byteArray = Encoding.UTF8.GetBytes(result);
            var stream = new MemoryStream(byteArray);
            stream.Position = 0;
            return File(stream, "text/plain");
        }


        [HttpGet("{moduleId}/textApisFile")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<string> TextApisFile([FromRoute] int moduleId)
        {
            string result = await moduleService.DownloadApiListAsync(moduleId);
            return result;
        }

        [HttpPost("{moduleId}/restoreClones")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task RestoreClones([FromRoute] int moduleId, [FromBody] List<int> apis)
        {
            await moduleService.CloneApiSubmit(moduleId, apis);
        }
    }
}
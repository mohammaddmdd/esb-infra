using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels.ModuleApiPostmanModels;
using ServiceBus.ApiGateway.Dashboard.Feature.Deployment;
using ServiceBus.Dashboard.Api.Helpers;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Postman.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Postman.Models;
using ServiceBus.Dashboard.Core.Business.Services;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.Feature.Postman
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ModuleApiPostmanController : DashboardApiController
    {
        private readonly IMapper mapper;
        private readonly IModuleApiPostmanService moduleApiPostmanService;

        public ModuleApiPostmanController(
            IModuleApiPostmanService moduleApiPostmanService,
            IMapper mapper,
            ILogger<ModuleApiPostmanController> logger,
            IHttpContextAccessor httpContextAccessor,
            IRoleService roleService,
            ICurrentUser currentUser,
            DeploymentOption deploymentOption)
            : base(logger, httpContextAccessor, roleService, currentUser, deploymentOption)
        {
            this.mapper = mapper;
            this.moduleApiPostmanService = moduleApiPostmanService;
        }

        [HttpPost("{moduleApiId}/item")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ModuleApiPostmanItemDTO> AddModuleApiPostmanItemAsync([FromBody] CreateModuleApiPostmanItemCommand command, int moduleApiId)
        {
            var moduleApiPostmanItemCreate = mapper.Map<ModuleApiPostmanItemCreateModel>(command);
            var moduleApiPostmanItem = await moduleApiPostmanService.AddModuleApiPostmanItemAsync(moduleApiPostmanItemCreate, moduleApiId);
            return mapper.Map<ModuleApiPostmanItemDTO>(moduleApiPostmanItem);
        }

        [HttpDelete("item/{moduleApiPostmanItemId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task DeleteModuleApiPostmanItems(long moduleApiPostmanItemId)
        {
            await moduleApiPostmanService.DeleteModuleApiPostmanItemsAsync(moduleApiPostmanItemId);
        }

        [HttpGet("{moduleId}/downloadModulePostman")]
        [ProducesResponseType(typeof(byte[]), StatusCodes.Status200OK)]
        public async Task<ActionResult> DownloadModulePostmanAsync([FromRoute] int moduleId)
        {
            string result = await moduleApiPostmanService.DownloadModulePostmanAsync(moduleId);
            var byteArray = Encoding.UTF8.GetBytes(result);

            return Ok(new DownloadPostmanDTO { Data = byteArray });
        }

        [HttpGet("{moduleApiId}/downloadModuleApiPostman")]
        [ProducesResponseType(typeof(byte[]), StatusCodes.Status200OK)]
        public async Task<ActionResult> DownloadModuleApiPostmanAsync([FromRoute] int moduleApiId)
        {
            string result = await moduleApiPostmanService.DownloadModuleApiPostmanAsync(moduleApiId);
            //string result = await moduleApiPostmanService.DownloadModuleApiPostmanAsync(moduleApiId, HttpContext.Request.GetEncodedUrl());
            var byteArray = Encoding.UTF8.GetBytes(result);

            return Ok(new DownloadPostmanDTO { Data = byteArray });
        }

        [HttpPut("item/{moduleApiPostmanItemId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ModuleApiPostmanItemDTO> UpdateModuleApiPostmanItem([FromBody] UpdateModuleApiPostmanItemCommand command, long moduleApiPostmanItemId)
        {
            var updateModuleApiPostmanItem = mapper.Map<ModuleApiPostmanItemUpdateModel>(command);
            var moduleApiPostmanItem = await moduleApiPostmanService.UpdateModuleApiPostmanItemAsync(updateModuleApiPostmanItem, moduleApiPostmanItemId);
            return mapper.Map<ModuleApiPostmanItemDTO>(moduleApiPostmanItem);
        }

        [ProducesResponseType(typeof(IEnumerable<ModuleApiPostmanItemDTO>), StatusCodes.Status200OK)]
        [HttpGet("{moduleApiId}/item")]
        public async Task<IEnumerable<ModuleApiPostmanItemDTO>> GetItems([FromRoute] int moduleApiId)
        {
            var apiInputOutputTypes = await moduleApiPostmanService.GetItemsList(moduleApiId);

            return mapper.Map<IEnumerable<ModuleApiPostmanItemDTO>>(apiInputOutputTypes);
        }

        [HttpGet("downloadAllPostmans")]
        [ProducesResponseType(typeof(byte[]), StatusCodes.Status200OK)]
        public async Task<ActionResult> DownloadAllPostmansAsync()
        {
            string result = await moduleApiPostmanService.DownloadAllModulePostmansAsync();
            var byteArray = Encoding.UTF8.GetBytes(result);

            return Ok(new DownloadPostmanDTO { Data = byteArray });
        }
    }
}
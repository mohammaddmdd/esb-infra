using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Scopes.Commands;
using ServiceBus.Dashboard.Feature.Scopes.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Dashboard.Feature.Scopes
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ScopesController : ControllerBase
    {
        private readonly IScopeService scopeService;
        private readonly IMapper mapper;
        private readonly ILogger<ScopesController> logger;
        private readonly IScopeExceptionFactory scopeExceptionFactory;
        private readonly IOAuthService oAuthService;

        public ScopesController(IMapper mapper, IScopeService scopeService, ILogger<ScopesController> logger,
            IScopeExceptionFactory scopeExceptionFactory,
            IOAuthService oAuthService)
        {
            this.scopeService = scopeService;
            this.oAuthService = oAuthService;
            this.mapper = mapper;
            this.logger = logger;
            this.scopeExceptionFactory = scopeExceptionFactory;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ScopeDTO>), StatusCodes.Status200OK)]

        public async Task<IEnumerable<ScopeDTO>> GetScopes()
        {
            var scopes = await scopeService.GetScopesAsync();
            return mapper.Map<IEnumerable<ScopeDTO>>(scopes);
        }

        [HttpGet("{scopeId}")]
        [ProducesResponseType(typeof(ScopeDTO), StatusCodes.Status200OK)]

        public async Task<ScopeDTO> GetScopes([FromRoute] int scopeId)
        {
            var scope = await scopeService.GetScopeAsync(scopeId);
            return mapper.Map<ScopeDTO>(scope);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{scopeId}")]

        public async Task DeleteScope([FromRoute] int scopeId)
        {
            await scopeService.DeleteScopeAsync(scopeId);
        }

        [HttpPost]
        [ProducesResponseType(typeof(ScopeDTO), StatusCodes.Status200OK)]

        public async Task<ScopeDTO> CreateScope([FromBody] CreateScopeCommand command)
        {
            Scope scope = mapper.Map<Scope>(command);
            await scopeService.AddScopeAsync(scope);
            return mapper.Map<ScopeDTO>(scope);
        }

        [HttpPut]
        [ProducesResponseType(typeof(ScopeDTO), StatusCodes.Status200OK)]

        public async Task<ScopeDTO> UpdateScopeAsync([FromBody] UpdateScopeCommand command)
        {
            Scope scopeUpdate = mapper.Map<Scope>(command);
            Scope scope = await scopeService.UpdateScopeAsync(scopeUpdate);
            return mapper.Map<ScopeDTO>(scope);
        }


        [HttpGet("ScopeModuleApi/{scopeModuleApiId}")]
        [ProducesResponseType(typeof(ScopeModuleApiDTO), StatusCodes.Status200OK)]
        public async Task<ScopeModuleApiDTO> GetScopeModuleApi([FromRoute] int scopeModuleApiId)
        {
            var scopeModuleApiDTO = await scopeService.GetScopeModuleApiAsync(scopeModuleApiId);
            return mapper.Map<ScopeModuleApiDTO>(scopeModuleApiDTO);
        }


        [ProducesResponseType(typeof(IEnumerable<ScopeModuleApiDTO>), StatusCodes.Status200OK)]
        [HttpGet("ScopeModuleApi/{scopeId}/Scope")]
        public async Task<IEnumerable<ScopeModuleApiDTO>> GetScopeModuleApis([FromRoute] int scopeId)
        {
            List<ScopeModuleApi> scopeModuleApis = await scopeService.GetScopeModuleApisAsync(scopeId);

            return mapper.Map<IEnumerable<ScopeModuleApiDTO>>(scopeModuleApis);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("ScopeModuleApi/{scopeModuleApiId}")]

        public async Task DeleteScopeModuleApi([FromRoute] int scopeModuleApiId)
        {
            await scopeService.DeleteScopeModuleApiAsync(scopeModuleApiId);
        }

        [HttpPost("ScopeModuleApi/")]
        [ProducesResponseType(typeof(ScopeModuleApiDTO), StatusCodes.Status200OK)]

        public async Task<ScopeModuleApiDTO> AddScopeModuleApi([FromBody] CreateScopeModuleApiCommand command)
        {
            ScopeModuleApi scopeModuleApi = mapper.Map<ScopeModuleApi>(command);

            await scopeService.AddScopeModuleApiAsync(scopeModuleApi);
            return mapper.Map<ScopeModuleApiDTO>(scopeModuleApi);
        }

    }
}
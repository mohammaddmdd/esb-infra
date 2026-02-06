using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.Dashboard.Core.Business.Options;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.Feature.OAuth
   
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OAuthController : ControllerBase
    {

        private readonly IMapper mapper;
        private readonly ILogger<OAuthController> logger;
        private readonly IOAuthService oAuthService;

       

        public OAuthController(IMapper mapper, ILogger<OAuthController> logger, 
            IOAuthService oAuthService)
        {
            this.mapper = mapper;
            this.logger = logger;
            this.oAuthService = oAuthService;
        }


        [HttpGet, Route("GetToken")]
        [ProducesResponseType(typeof(OAuthResponseModel), StatusCodes.Status200OK)]
        public async Task<OAuthResponseModel> GetToken()
        {
            var oAuthResponseModel = await this.oAuthService.GetTokenAsync();
            return mapper.Map<OAuthResponseModel>(oAuthResponseModel);
        }

        [HttpPost, Route("AddScope")]
        [ProducesResponseType(typeof(OAuthResponseModel), StatusCodes.Status200OK)]

        public async Task<OAuthResponseModel> AddScope([FromBody] OAuthScopeCreateModel oAuthScopeCreateModel)
        {
            var oAuthResponseModel = await this.oAuthService.AddScopeAsync(oAuthScopeCreateModel);
            return mapper.Map<OAuthResponseModel>(oAuthResponseModel);
        }

        [HttpDelete, Route("DeleteScope")]
        [ProducesResponseType(typeof(OAuthResponseModel), StatusCodes.Status200OK)]

        public async Task<OAuthResponseModel> DeleteScope([FromBody] OAuthScopeDeleteModel oAuthScopeDeleteModel)
        {
            var oAuthResponseModel = await this.oAuthService.DeleteScopeAsync(oAuthScopeDeleteModel);
            return mapper.Map<OAuthResponseModel>(oAuthResponseModel);
        }


    }
}

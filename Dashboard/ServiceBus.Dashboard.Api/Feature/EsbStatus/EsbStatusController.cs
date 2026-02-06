using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Account.Commands;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Account.Models;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Auth.Commands;
using ServiceBus.Dashboard.Core.Business.Entities;
using ServiceBus.Dashboard.Core.Business.Services;
using ServiceBus.Dashboard.Feature.EsbStatus.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;


namespace ServiceBus.Dashboard.Api.Feature.Account
{

    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EsbStatusController : ControllerBase
    {
        public IConfiguration Configuration { get; }

        public EsbStatusController(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        [HttpGet, Route("getHealth")]
        [ProducesResponseType(typeof(EsbStatusDTO), StatusCodes.Status200OK)]

        public async Task<EsbStatusDTO> GetHealth()
        {
            string readResult;
            using (HttpClient httpClient = new HttpClient())
            {
                using (HttpResponseMessage response = await httpClient.GetAsync(Configuration.GetValue<string>("AppConfig:HealthConfiguration")))
                {
                    readResult = await response.Content.ReadAsStringAsync();
                }
            }

            EsbStatusDTO esbStatusDTO = new EsbStatusDTO(readResult);
            return esbStatusDTO;
        }


    }
}

using System;
using AutoMapper;
using System.ComponentModel;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authorization;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.Dashboard.Api;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BankVersion.Models;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BankVersion.Commands;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace ServiceBus.Dashboard.Api.Feature.BankVersions
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BankVersionController : ControllerBase
    {
        private readonly IBankVersionService bankVersionService;
        private readonly IMapper mapper;
        private readonly ILogger<BankVersionController> logger;
        private readonly InfraAppSettingHandler _infraAppSettingHandler;
        public BankVersionController(IBankVersionService _bankVersionService, IMapper _mapper, ILogger<BankVersionController> _logger,
            InfraAppSettingHandler infraAppSettingHandler)
        {
            bankVersionService = _bankVersionService;
            mapper = _mapper;
            logger = _logger;
            _infraAppSettingHandler = infraAppSettingHandler;
        }

        [HttpGet]
        public async Task<List<BankVersionDTO>> GetAll()
        {
            List<BankVersion> bankVersions = await bankVersionService.GetAsync();
            var mapping = mapper.Map<List<BankVersion>, List<BankVersionDTO>>(bankVersions);
            return mapping;
        }

        [ProducesResponseType(typeof(BankVersionDTO), StatusCodes.Status200OK)]
        [HttpGet("{bankVersionId}")]
        public async Task<BankVersionDTO> GetBankVersion([FromRoute] Guid bankVersionId)
        {
            var bankVersion = await bankVersionService.GetByIdAsync(bankVersionId);
            return mapper.Map<BankVersion, BankVersionDTO>(bankVersion);
        }

        [ProducesResponseType(typeof(BankVersionDTO), StatusCodes.Status200OK)]
        [HttpPost]
        public async Task<BankVersionDTO> CreateBankVersion([FromBody] CreateBankVersionCommand command)
        {
            var version = _infraAppSettingHandler.GetVersionFile(command.Using_Version.ToString());
            command.Using_Version = version.ToString();

            var bankVersion = mapper.Map<CreateBankVersionCommand, BankVersion>(command);
            await bankVersionService.CreateAsync(bankVersion);
            return mapper.Map<BankVersionDTO>(bankVersion);
        }
        [HttpPut]
        [ProducesResponseType(typeof(BankVersionDTO), StatusCodes.Status200OK)]
        public async Task<BankVersionDTO> UpdateBankVersion([FromBody] UpdateBankVersionCommand updatedBankVersion)
        {
            var version = _infraAppSettingHandler.GetVersionFile(updatedBankVersion.Using_Version.ToString());
            updatedBankVersion.Using_Version = version.ToString();
            var map = mapper.Map<BankVersion>(updatedBankVersion);
            var bankVersion = await bankVersionService.UpdateAsync(map);
            return mapper.Map<BankVersionDTO>(bankVersion);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{bankVersionId}")]
        public async Task DeleteBankVersion([FromRoute] Guid bankVersionId)
        {
            await bankVersionService.DeleteAsync(bankVersionId);
        }
    }
}

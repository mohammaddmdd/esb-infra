
using System;
using AutoMapper;
using System.ComponentModel;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authorization;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BankBins.Models;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BankBins.Commands;

namespace ServiceBus.Dashboard.Api.Feature.BankBins
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BankBinController : ControllerBase
    {
        private readonly IBankBinService bankBinService;
        private readonly IMapper mapper;
        private readonly ILogger<BankBinController> logger;
        public BankBinController(IBankBinService _bankBinService, IMapper _mapper, ILogger<BankBinController> _logger)
        {
            bankBinService = _bankBinService;
            mapper = _mapper;
            logger = _logger;

        }

        [HttpGet]
        public async Task<List<BankBinDTO>> GetAll()
        {
            List<BankBin> bankBins = await bankBinService.GetAsync();
            var mapping = mapper.Map<List<BankBinDTO>>(bankBins);
            return mapping;
        }

        [ProducesResponseType(typeof(BankBinDTO), StatusCodes.Status200OK)]
        [HttpGet("{bankBinId}")]
        [DisplayName("گرفتن بین بانکی")]

        public async Task<BankBinDTO> GetBankBin([FromRoute] Guid bankBinId)
        {
            var bankBin = await bankBinService.GetByIdAsync(bankBinId);
            return mapper.Map<BankBinDTO>(bankBin);
        }

        [ProducesResponseType(typeof(BankBinDTO), StatusCodes.Status200OK)]
        [HttpPost]
        [DisplayName("ایجاد بین بانکی")]
        public async Task<BankBinDTO> CreateBankBin([FromBody] CreateBankBinCommand command)
        {
            var bankBin = mapper.Map<BankBin>(command);
            await bankBinService.CreateAsync(bankBin);
            logger.AddBankBin(bankBin.Id);

            return mapper.Map<BankBinDTO>(bankBin);
        }
        [HttpPut]
        [ProducesResponseType(typeof(BankBinDTO), StatusCodes.Status200OK)]
        [DisplayName("ویرایش بین بانکی")]
        public async Task<BankBinDTO> UpdateBankBin([FromBody] UpdateBankBinCommand updatedBankBin)
        {
            var map = mapper.Map<BankBin>(updatedBankBin);
            var bankBin = await bankBinService.UpdateAsync(map);

            logger.UpdateBankBin(bankBin.Id);
            return mapper.Map<BankBinDTO>(bankBin);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{bankBinId}")]
        [DisplayName("حذف بین بانکی")]
        public async Task DeleteBankBin([FromRoute] Guid bankBinId)
        {
            await bankBinService.DeleteAsync(bankBinId);
            logger.DeleteBankBin(bankBinId);
        }
    }
}

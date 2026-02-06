using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.Dashboard.Api.SharedModel.Feature.MsgMapping.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api.SharedModel.Feature.MsgMapping.Command;

namespace ServiceBus.Dashboard.Api.Feature.MsgMapping
{

    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MsgMappingController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IMsgMappingService _msgMappingService;
        private readonly ILogger<MsgMappingController> _logger;

        public MsgMappingController(IMsgMappingService msgMappingService, IMapper mapper, ILogger<MsgMappingController> logger)
        {
            _msgMappingService = msgMappingService;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpPost, Route("GetMsgMapping")]
        [ProducesResponseType(typeof(List<MsgMappingDtO>), StatusCodes.Status200OK)]
        public async Task<List<MsgMappingDtO>> GetMsgMapping()
        {
            return _mapper.Map<List<MsgMappingDtO>>(await _msgMappingService.GetList());
        }
        
        [HttpPost, Route("InsertMsgMapping")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> InsertMsgMapping(MsgMappingCommand msgMappingCommand)
        {
            var model = _mapper.Map<MsgMappingBaseModel>(msgMappingCommand);
            return await _msgMappingService.Insert(model);
        }

        [HttpPost, Route("DeleteMsgMapping")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> DeleteMsgMapping(MsgMappingCommand msgMappingCommand)
        {
            var model = _mapper.Map<MsgMappingBaseModel>(msgMappingCommand);
            return await _msgMappingService.Delete(model);
        }

        [HttpPost, Route("FillRedisByAllMsgMapping")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> FillResultMessageOnRedis()
        {
            return await _msgMappingService.FillRedisByAllMsgMapping();
        }
    }
}

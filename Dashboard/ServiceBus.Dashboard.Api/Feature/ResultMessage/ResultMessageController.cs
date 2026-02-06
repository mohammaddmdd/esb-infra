using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.Dashboard.Api.SharedModel.Feature.ResultMessage.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api.SharedModel.Feature.ResultMessage.Command;

namespace ServiceBus.Dashboard.Api.Feature.ResultMessage
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ResultMessageController
    {
        private readonly IMapper _mapper;
        private readonly IResultMessageService _resultMessageService;
        private readonly ILogger<ResultMessageController> _logger;


        public ResultMessageController(IResultMessageService resultMessageService, IMapper mapper, ILogger<ResultMessageController> logger)
        {
            _resultMessageService = resultMessageService;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpPost, Route("GetResultMessage")]
        [ProducesResponseType(typeof(IEnumerable<ResultMessageDTO>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<ResultMessageDTO>> GetResultMessage()
        {
            return _mapper.Map<IEnumerable<ResultMessageDTO>>(await _resultMessageService.GetList());
        }

        [HttpPost, Route("InsertResultMessage")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> InsertResultMessage([FromBody] InsertOrUpdateResultMessageCommand resultMessageCommand)
        {
            var model = _mapper.Map<ResultMessageInsertOrUpdateModel>(resultMessageCommand);
            return await _resultMessageService.Insert(model);
           // return _mapper.Map<IEnumerable<ResultMessageDTO>>(await _resultMessageService.GetList());
        }

        [HttpPost, Route("UpdateResultMessage")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> UpdateResultMessage([FromBody] InsertOrUpdateResultMessageCommand resultMessageCommand)
        {
            var model = _mapper.Map<ResultMessageInsertOrUpdateModel>(resultMessageCommand);
          return  await _resultMessageService.Update(model);
            //return _mapper.Map<IEnumerable<ResultMessageDTO>>(await _resultMessageService.GetList());
        }

        [HttpPost, Route("DeleteResultMessage")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> DeleteResultMessage(int rsCode)
        {
            return await _resultMessageService.Delete(rsCode);
            //return _mapper.Map<IEnumerable<ResultMessageDTO>>(await _resultMessageService.GetList());
        }

        [HttpPost, Route("FillResultMessageOnRedis")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> FillResultMessageOnRedis()
        {
            return await _resultMessageService.FillRedisByAllResultMessage();
        }
    }
}

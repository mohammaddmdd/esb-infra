using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;
using ServiceBus.ApiGateway.BTS.Contracts.AsyncRequests.Command;
using ServiceBus.ApiGateway.BTS.Contracts.AsyncRequests.Command.CommandModels;
using ServiceBus.ApiGateway.BTS.Contracts.AsyncRequests.Command.DTOs;

namespace ServiceBus.ApiGateway.BTS.Controller
{
    [Route("BTM/AsyncRequest")]
    [Route("BTS/AsyncRequest")]
    [ApiController]
    public class AsyncRequestController : ControllerBase
    {
        private readonly IAsyncRequestCommandServices _asyncRequestCommandServices;

        public AsyncRequestController(IAsyncRequestCommandServices asyncRequestCommandServices)
        {
            _asyncRequestCommandServices = asyncRequestCommandServices;
        }

        [Route("RestoreInprogressAsyncs")]
        [HttpPost]
        public async Task<bool> RestoreInprogressAsyncs(RestoreAsyncRequestCommand command)
        {
            return await _asyncRequestCommandServices.RestoreInprogressAsyncs(command);
        }
        
        [Route("GetOrInsertAsyncReq")]
        [HttpPost]
        public async Task<ApiResult<AsyncRequestDTO>> GetOrInsertAsyncReq(AddAsyncRequestCommand command)
        {
            return await _asyncRequestCommandServices.GetOrInsertAsyncReq(command);
        }

        //[Route("UpdateAsyncReq")]
        //[HttpPost]
        //public async Task<ApiResult<bool>> UpdateAsyncReq(UpdateAsyncRequestCommand command)
        //{
        //    return await _asyncRequestCommandServices.UpdateAsyncReq(command);

        //}

        
    }
}

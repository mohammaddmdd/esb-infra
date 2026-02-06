using ServiceBus.ApiGateway.BTS.Contracts.AsyncRequests.Command.CommandModels;
using ServiceBus.ApiGateway.BTS.Contracts.AsyncRequests.Command.DTOs;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;

namespace ServiceBus.ApiGateway.BTS.Contracts.AsyncRequests.Command
{
    public interface IAsyncRequestCommandServices
    {
        Task<ApiResult<AsyncRequestDTO>> GetOrInsertAsyncReq(AddAsyncRequestCommand command);

        //Task<ApiResult<bool>> UpdateAsyncReq(UpdateAsyncRequestCommand command);
        Task<bool> RestoreInprogressAsyncs(RestoreAsyncRequestCommand command);

    }
}

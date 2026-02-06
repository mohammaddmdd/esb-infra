using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;
using ServiceBus.ApiGateway.Core.Business.Models.AsyncInquiry;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTS.Contracts.AsyncInquiry.Service
{
    public interface IAsyncInquiryService
    {
        Task<ApiResult<AsyncInquiryResponseEmptyDto>> InsertRequestToDb(AsyncInquiryRequestDto requestDto);
        Task<ApiResult<AsyncInquiryResponseDto>> GetResponse(string trackerId, int? pageNo = null, int? count = null, int? refId = null);
    }
}

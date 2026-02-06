using Microsoft.AspNetCore.Mvc;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;
using ServiceBus.ApiGateway.BTS.Contracts.AsyncInquiry;
using ServiceBus.ApiGateway.BTS.Contracts.AsyncInquiry.Service;
using ServiceBus.ApiGateway.Core.Business.Models.AsyncInquiry;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTS.Controller
{
    [Route("BTM/AsyncInquiry")]
    [Route("BTS/AsyncInquiry")]
    [ApiController]
    public class AsyncInquiryController : ControllerBase
    {
        private readonly IAsyncInquiryService asyncInquiryService;

        public AsyncInquiryController(IAsyncInquiryService asyncInquiryService)
        {
            this.asyncInquiryService = asyncInquiryService;
        }

        [Route("InsertReq")]
        [HttpPost]
        public async Task<ApiResult<AsyncInquiryResponseEmptyDto>> InsertAsyncInquiry(AsyncInquiryRequestDto request)
        {
            return await asyncInquiryService.InsertRequestToDb(request);
        }

        //[Route("GetResult/{trackerId}")]
        //[HttpGet]
        //public async Task<ApiResult<AsyncInquiryResponseDto>> GetAsyncInquiry([FromRoute] string trackerId, [FromQuery] int? page, [FromQuery] int? count, [FromQuery] int? refId)
        //{
        //    //if (page.HasValue && page < 1) page = 1;
        //    //if (count.HasValue && count < 1) count = 1;

        //    return await asyncInquiryService.GetResponse(trackerId, page, count, refId);
        //}

        [Route("GetResult")]
        [HttpPost]
        public async Task<ApiResult<AsyncInquiryResponseDto>> GetAsyncInquiry(AsyncInquiryReportDto asyncInquiryReportDto)
        {
            //if (page.HasValue && page < 1) page = 1;
            //if (count.HasValue && count < 1) count = 1;

            return await asyncInquiryService.GetResponse(asyncInquiryReportDto.TrackerId, asyncInquiryReportDto.Page, asyncInquiryReportDto.Count, asyncInquiryReportDto.RefId);
        }

    }
}

using BTM.Domain.AsyncInqueryRequest;
using BTM.Domain.AsyncRequests;
using Castle.Core.Logging;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;
using ServiceBus.ApiGateway.BTS.Contracts.AsyncInquiry.Service;
using ServiceBus.ApiGateway.Core.Business.Models.AsyncInquiry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.BTM.Domain;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.BTM.Helpers;
using Elasticsearch.Net;
using Microsoft.EntityFrameworkCore;

namespace ServiceBus.ApiGateway.BTS.ApplicationService.AsyncInquiries
{
    public class AsyncInquiryService : IAsyncInquiryService
    {
        private readonly TransactionsContext context;
        private readonly ILogger<AsyncInquiryService> _logger;
        private readonly Options _options;

        public AsyncInquiryService(
            TransactionsContext context,
            ILogger<AsyncInquiryService> logger,
            Options options)
        {
            this.context = context;
            _logger = logger;
            this._options = options;
        }

        public async Task<ApiResult<AsyncInquiryResponseEmptyDto>> InsertRequestToDb(AsyncInquiryRequestDto requestDto)
        {
            _logger.LogDebug($"RId- {requestDto?.RequestId} - InsertRequestToDb  TrackerId: {requestDto?.TrackerId}.");

            ApiResult<AsyncInquiryResponseEmptyDto> result = null;
            try
            {
                var trxPart = requestDto.TrackerId.SplitString("-").ToList();
                if (!requestDto.BypassTrxDate && new string(trxPart[2].Take(17).ToArray()).ToDateTimeWithFormat("yyyyMMddHHmmssfff", out var dateTimePart) && dateTimePart <= _options.Btm.TrxArchiveDateTime.Value.AddDays(1))
                {
                    _logger.LogWarning($"RId- {requestDto.RequestId} - TrackerId Archive in {_options.Btm.TrxArchiveDateTime} - {requestDto.TrackerId}.");

                    result = await ApiResultFailed<AsyncInquiryResponseEmptyDto>.Create("تاریخ تراکنش نامعتبر است", 1984);
                }

                var inquiryRequest = new AsyncInquiry()
                {
                    TrackerId = requestDto.TrackerId,
                    RequestId = requestDto.RequestId,
                    RegistrationDate = requestDto.RegistrationDate,
                    ClientId = requestDto.ClientId,
                    State = requestDto.BigFiles.Any() ? 3 : 0,
                    ModuleApiId = requestDto.ModuleApiId,
                    CallbackUrl = requestDto.CallbackUrl,
                    CompleteDate = null,
                    ExecutorZone = requestDto.RequestZone.Serialize(),
                    RetryableRsCodes = requestDto.RetryableRsCodes.Aggregate((a, b) => a + ',' + b),
                    MaxTryTime = requestDto.MaxTryTime,
                    AsyncQAddress = requestDto.AsyncQAddress,
                    QueueRequest = requestDto.QueueRequest.ToSafeJson(),
                    AsyncInquiryDetails = requestDto.Requests.Select(m => new AsyncInquiryDetail
                    {
                        RefId = m.RefId,
                        RequestBody = m.Body,
                        RetryCount = 0,
                        LastTryTime = DateTime.MinValue,
                        UpdateDate = DateTime.Now,
                        ResponseBody = null,
                        ResponseDate = null,
                        RsCode = null,
                    }).ToList(),
                    AsyncInquiryFiles = requestDto.BigFiles.Select(m => new AsyncInquiryFile
                    {
                        Path = m,
                        State = 0,
                        UpdateDate = DateTime.Now
                    }).ToList(),
                };


                if (result == null)
                {
                    var asyncInquiryDb = await context.AsyncInquiry.FindAsync(requestDto.TrackerId);
                    if (asyncInquiryDb == null)
                    {
                        context.AsyncInquiry.Add(inquiryRequest);
                        await context.SaveChangesAsync();

                        //asyncInquiryDb = await context.AsyncInquiry.FindAsync(requestDto.TrackerId);
                        var viewModel = new AsyncInquiryResponseEmptyDto();

                        result = await ApiResultSuccess<AsyncInquiryResponseEmptyDto>.Create(viewModel);
                        _logger.LogInformation($"RId- {requestDto.RequestId} - InsertModelToDb TrackerId: {requestDto.TrackerId}");
                    }
                    else
                    {
                        var viewModel = new AsyncInquiryResponseEmptyDto();
                        result = await ApiResultSuccess<AsyncInquiryResponseEmptyDto>.Create(viewModel, "شناسه پیگیری تکراری است", 2942);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {requestDto?.RequestId} - InsertRequestToDb {requestDto?.TrackerId} - {ex.Message}");
                result = await ApiResultFailed<AsyncInquiryResponseEmptyDto>.Create(ex.Message);
            }
            _logger.LogDebug($"RId- {requestDto?.RequestId} - InsertRequestToDb finished. {requestDto?.TrackerId} - RsCode:{result?.RsCode}");

            return result;
        }

        public async Task<ApiResult<AsyncInquiryResponseDto>> GetResponse(string trackerId, int? pageNo = null, int? count = null, int? refId = null)
        {
            _logger.LogDebug($"GetResponse TrackerId: {trackerId}.");

            try
            {
                if (string.IsNullOrWhiteSpace(trackerId))
                    return await ApiResultSuccess<AsyncInquiryResponseDto>.Create(null, "شناسه پیگیری وارد نشده است", 2225);

                AsyncInquiry asyncInquiryDb = new();

                if (pageNo == null && count == null && refId == null)
                    return await ApiResultSuccess<AsyncInquiryResponseDto>.Create(null, "فیلتر ورودی وارد نشده است", 1038);

                if (refId.HasValue)
                    asyncInquiryDb = await context.AsyncInquiry
                        .Include(m => m.AsyncInquiryDetails.Where(m => m.RefId == refId.Value)).FirstOrDefaultAsync(m => m.TrackerId == trackerId);
                else if (pageNo == null || count == null)
                    return await ApiResultSuccess<AsyncInquiryResponseDto>.Create(null, "فیلتر ورودی وارد نشده است", 1038);
                else if (pageNo < 1 || count < 1 )
                    return await ApiResultSuccess<AsyncInquiryResponseDto>.Create(null, "فیلتر ورودی نامعتبر است", 1038);
                else if (count > 200)
                    return await ApiResultSuccess<AsyncInquiryResponseDto>.Create(null, "حداکثر تعداد قابل بازگردانی 200 رکورد می‌باشد", 1038);


                asyncInquiryDb = await context.AsyncInquiry
                    .Include(m => m.AsyncInquiryDetails.Skip((pageNo.Value - 1) * count.Value).Take(count.Value)).FirstOrDefaultAsync(m => m.TrackerId == trackerId);

                if (asyncInquiryDb == null)
                    return await ApiResultSuccess<AsyncInquiryResponseDto>.Create(null, "شناسه پیگیری یافت نشد", 809);


                if (asyncInquiryDb.State == 4)
                    return await ApiResultSuccess<AsyncInquiryResponseDto>.Create(null, asyncInquiryDb.FileErrorResponse, 0);

                int totalCount = await context.AsyncInquiryDetail.CountAsync(m => m.AsyncInquiry.TrackerId == trackerId);


                var viewModel = new AsyncInquiryResponseDto()
                {
                    State = asyncInquiryDb.State,
                    TotalCount = totalCount,
                    InquiryResults = asyncInquiryDb.AsyncInquiryDetails.Where(m => m.IsCompleted).Select(m => m.ResponseBody?.JsonDeserialize<object>()).ToList()
                };

                return await ApiResultSuccess<AsyncInquiryResponseDto>.Create(viewModel);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"TrackerId: {trackerId}, GetResponse: {ex.Message}.");
                return await ApiResultFailed<AsyncInquiryResponseDto>.Create("خطا در پردازش درخواست در سیستم بانکی");
            }
        }
    }
}

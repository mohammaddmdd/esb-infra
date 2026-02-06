using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.Data;
using ServiceBus.ApiGateway.BTM.GeneralModels;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Models;
using ServiceBus.ApiGateway.Core.Business.Models;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Controller
{
    [Route("BTM/AsyncRequest")]
    [ApiController]
    public class AsyncRequestController : BaseApiController
    {
        private readonly Options _options;

        public AsyncRequestController(ILogger<ArdController> logger, IOptions<Options> options, TransactionsContext context) : base(context, logger)
        {
            _options = options.Value;
        }

        [Route("GetOrInsertAsyncReq")]
        [HttpPost]
        public async Task<ApiResult<AsyncRequestViewModel>> GetOrInsertAsyncReq(AsyncRequestSmallInsertModel model)
        {
            logger.LogInformation($"RId- {model?.RequestId} - GetOrInsertAsyncReq  TrackerId: {model?.TrackerId}");

            ApiResult<AsyncRequestViewModel> result = null;
            try
            {
                var asyncRequest = new AsyncRequest()
                {
                    TrackerId = model.TrackerId,
                    RequestId = model.RequestId,
                    RegistrationDate = model.RegistrationDate,
                    ClientId = model.ClientId,
                    State = model.State,
                    ModuleApiId = model.ModuleApiId,
                    CallbackUrl = model.CallbackUrl,
                    CompleteDate = null,
                    RequestZone = model.RequestZone,
                    TransactionIds = model.TransactionIds
                };

                var trxPart = model.TrackerId.SplitString("-").ToList();

                if (trxPart[2].ToDateTimeWithFormat("yyyyMMddHHmmssfff", out var dateTimePart) && dateTimePart <= _options.Btm.TrxArchiveDateTime)
                {
                    logger.LogWarning($"RId- {model.RequestId} - TrackerId Archive in {_options.Btm.TrxArchiveDateTime} - {model.TrackerId}.");
                    var viewModel = AsyncRequestViewModel.Set(model);
                    result = await ApiResultFailed<AsyncRequestViewModel>.Create("تاریخ تراکنش نامعتبر است", 1984, viewModel);
                }

                if (result == null)
                {
                    if (await InsertAsyncReq(asyncRequest))
                    {
                        var viewModel = AsyncRequestViewModel.Set(model);
                        result = await ApiResultSuccess<AsyncRequestViewModel>.Create(viewModel);
                        logger.LogInformation($"RId- {model.RequestId} - InsertModelToDb TrackerId:{model.TrackerId}");
                    }
                    else
                    {
                        var dbModel =await Context.AsyncRequests.FirstOrDefaultAsync(f => f.TrackerId == model.TrackerId);
                        var viewModel = CreateAsyncRequestViewModelFromDbModel(dbModel);
                        result = await ApiResultFailed<AsyncRequestViewModel>.Create("شناسه پیگیری تکراری است", 2942, viewModel);
                        logger.LogInformation($"RId- {model.RequestId} - ModelExistsInDB TrackerId:{model.TrackerId}");
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"RId- {model?.RequestId} - GetOrInsertAsyncReq {model?.TrackerId} - {ex.Message}");
                result = await ApiResultFailed<AsyncRequestViewModel>.Create(ex.Message);
            }
            logger.LogInformation($"RId- {model?.RequestId} - GetOrInsertAsyncReq finished. {model?.TrackerId} - RsCode:{result?.RsCode}");

            return result;
        }


        [Route("UpdateAsyncReq")]
        [HttpPost]
        public async Task<ApiResult<bool>> UpdateAsyncReq(AsyncRequestUpdateModel model)
        {
            logger.LogInformation($"RId- {model?.RequestId} - UpdateAsyncReq  TrackerId: {model?.TrackerId}");

            ApiResult<bool> result = null;
            try
            {
                if (model == null || string.IsNullOrEmpty(model.TrackerId))
                    result = await ApiResultFailed<bool>.Create();
                else
                {
                    var updateResult = await UpdateAsyncReqWithSmallModel(model);

                    if (updateResult)
                        result = await ApiResultSuccess<bool>.Create(true);
                    else
                        result = await ApiResultFailed<bool>.Create();
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"RId- {model?.RequestId} - UpdateAsyncReq {model?.TrackerId} - {ex.Message}");
                result = await ApiResultFailed<bool>.Create(ex.Message);
            }

            logger.LogInformation($"RId- {model?.RequestId} - UpdateAsyncReq finished. {model?.TrackerId} - RsCode:{result?.RsCode}");

            return result;
        }

        #region PrivateMethods

        private async Task<bool> InsertAsyncReq(AsyncRequest entityModel)
        {
            try
            {
                await Context.AsyncRequests.AddAsync(entityModel);
                await Context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                ReCreateDbContext();
                return false;
            }
            return true;
        }

        private async Task<bool> UpdateAsyncReqWithSmallModel(AsyncRequestUpdateModel model)
        {
            try
            {
                var dbModel = await Context.AsyncRequests.FirstOrDefaultAsync(f => f.TrackerId == model.TrackerId);
                if (dbModel == null)
                    return false;

                dbModel.State = model.State;
                dbModel.CompleteDate = model.CompleteDate;
                dbModel.ResponseBody = model.ResponseBody;

                await Context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                ReCreateDbContext();
                return false;
            }
            return true;
        }

        private AsyncRequestViewModel CreateAsyncRequestViewModelFromDbModel(AsyncRequest dbModel)
        {
            if (dbModel == null)
                return null;

            return new AsyncRequestViewModel
            {
                RequestId = dbModel.RequestId,
                CallbackUrl = dbModel.CallbackUrl,
                ClientId = dbModel.ClientId,
                ModuleApiId = dbModel.ModuleApiId,
                State = dbModel.State,
                RequestZone = dbModel.RequestZone,
                TransactionIds = dbModel.TransactionIds,
                TrackerId = dbModel.TrackerId,
                CompleteDate = dbModel.CompleteDate,
                RegistrationDate = dbModel.RegistrationDate
            };
        }

        #endregion
    }
}

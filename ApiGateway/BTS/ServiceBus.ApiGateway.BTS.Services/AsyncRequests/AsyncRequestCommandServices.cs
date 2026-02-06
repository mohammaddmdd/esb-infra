using System.Threading.Tasks;
using ServiceBus.ApiGateway.BTS.Contracts.AsyncRequests.Command;
using ServiceBus.ApiGateway.BTS.Contracts.AsyncRequests.Command.CommandModels;
using ServiceBus.ApiGateway.BTS.Contracts.AsyncRequests.Command.DTOs;
using Microsoft.Extensions.Logging;
using SharedLibrary_Temp;
using System;
using System.Linq;
using ServiceBus.ApiGateway.BTS.ApplicationService._0_Shared;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;
using BTM.Domain.AsyncRequests;
using ServiceBus.ApiGateway.BTM.Domain;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTS.ApplicationService.AsyncRequests
{
    public class AsyncRequestCommandServices : IAsyncRequestCommandServices
    {
        #region properties & constructors

        private readonly Options _options;
        private readonly ILogger _logger;
        private readonly IMapper _mapper;
        private readonly NodeControlManager nodeControlManager;
        private readonly IAsyncRequestCommandRepository _commandRepository;

        public AsyncRequestCommandServices(
            IAsyncRequestCommandRepository commandRepository,
            Options options,
            ILogger<AsyncRequestCommandServices> logger,
            IMapper mapper,
            NodeControlManager nodeControlManager)
        {
            _commandRepository = commandRepository;
            _options = options;
            _logger = logger;
            _mapper = mapper;
            this.nodeControlManager = nodeControlManager;
        }

        #endregion

        public async Task<ApiResult<AsyncRequestDTO>> GetOrInsertAsyncReq(AddAsyncRequestCommand command)
        {
            _logger.LogDebug($"RId- {command?.RequestId} - GetOrInsertAsyncReq  TrackerId: {command?.TrackerId}.");

            ApiResult<AsyncRequestDTO> result = null;
            try
            {
                var newAsyncRequest = new AsyncRequest()
                {
                    TrackerId = command.TrackerId,
                    RequestId = command.RequestId,
                    RegistrationDate = command.RegistrationDate,
                    ClientId = command.ClientId,
                    State = 0,
                    ModuleApiId = command.ModuleApiId,
                    CallbackUrl = command.CallbackUrl,
                    CompleteDate = null,
                    RequestZone = null,
                    ExecutorZone = command.RequestZone.Serialize(),
                    TransactionIds = command.TransactionIds,
                    AcceptableRsCodes = command.AcceptableRsCodes.Aggregate((a, b) => a + ',' + b),
                    MaxTryTime = command.MaxTryTime,
                    RequestBody = command.RequestBody,
                    LastTryTime = DateTime.Now,
                    AsyncQAddress = command.AsyncQAddress,
                    QueueRequest = command.QueueRequest.ToJson()
                };

                var trxPart = command.TrackerId.SplitString("-").ToList();
                if (!command.BypassTrxDate && new string(trxPart[2].Take(17).ToArray()).ToDateTimeWithFormat("yyyyMMddHHmmssfff", out var dateTimePart) && dateTimePart <= _options.Btm.TrxArchiveDateTime.Value.AddDays(1))
                {
                    _logger.LogWarning($"RId- {command.RequestId} - TrackerId Archive in {_options.Btm.TrxArchiveDateTime} - {command.TrackerId}.");

                    var viewModel = ExtractAsDto(command);
                    result = await ApiResultFailed<AsyncRequestDTO>.Create("تاریخ تراکنش نامعتبر است", 1984, viewModel);
                }

                if (result == null)
                {
                    if (await _commandRepository.AddIfNotExist(newAsyncRequest, "AsyncRequest", nodeControlManager.GetNodeKey()))
                    {
                        var viewModel = ExtractAsDto(command);
                        result = await ApiResultSuccess<AsyncRequestDTO>.Create(viewModel);
                        _logger.LogInformation($"RId- {command.RequestId} - InsertModelToDb TrackerId: {command.TrackerId}");
                    }
                    else
                    {
                        var alreadyExistedAsyncRequest = await _commandRepository.GetByTrackerIdAsync(command.TrackerId);

                        if (alreadyExistedAsyncRequest.RequestId == command.RequestId && alreadyExistedAsyncRequest.State == 2)
                        {
                            alreadyExistedAsyncRequest.State = 0;
                            alreadyExistedAsyncRequest.LastTryTime = DateTime.Now;
                            await _commandRepository.Update();
                            _logger.LogInformation($"RId- {command.RequestId} - RetryDetected. TrackerId: {command.TrackerId}");
                            var viewModel = ExtractAsDto(command);
                            result = await ApiResultSuccess<AsyncRequestDTO>.Create(viewModel);
                        }
                        else if (alreadyExistedAsyncRequest.RequestId != command.RequestId && alreadyExistedAsyncRequest.RegistrationDate.AddDays(1) > DateTime.Now)
                        {
                            alreadyExistedAsyncRequest.State = 2;
                            alreadyExistedAsyncRequest.RegistrationDate = DateTime.Now;
                            alreadyExistedAsyncRequest.LastTryTime = DateTime.Now;
                            await _commandRepository.Update();

                            var viewModel = ExtractAsDto(command);
                            result = await ApiResultSuccess<AsyncRequestDTO>.Create(viewModel);
                            _logger.LogInformation($"RId- {command.RequestId} - Retry Async detected. TrackerId: {command.TrackerId}");
                        }
                        else
                        {
                            var dto = _mapper.Map<AsyncRequestDTO, AsyncRequest>(alreadyExistedAsyncRequest);
                            result = await ApiResultFailed<AsyncRequestDTO>.Create("شناسه پیگیری تکراری است", 2942, dto);
                            _logger.LogInformation($"RId- {command.RequestId} - ModelExistsInDB TrackerId: {command.TrackerId}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {command?.RequestId} - GetOrInsertAsyncReq {command?.TrackerId} - {ex.Message}");
                result = await ApiResultFailed<AsyncRequestDTO>.Create(ex.Message);
            }
            _logger.LogDebug($"RId- {command?.RequestId} - GetOrInsertAsyncReq finished. {command?.TrackerId} - RsCode:{result?.RsCode}");

            return result;

        }

        //public async Task<ApiResult<bool>> UpdateAsyncReq(UpdateAsyncRequestCommand command)
        //{

        //    _logger.LogInformation($"RId- {command?.RequestId} - UpdateAsyncReq  TrackerId: {command?.TrackerId}");

        //    ApiResult<bool> result = null;
        //    try
        //    {
        //        if (command == null || string.IsNullOrEmpty(command.TrackerId))
        //            result = await ApiResultFailed<bool>.Create();
        //        else
        //        {
        //            var updateResult = await Update(command);

        //            if (updateResult)
        //                result = await ApiResultSuccess<bool>.Create(true);
        //            else
        //                result = await ApiResultFailed<bool>.Create();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, $"RId- {command?.RequestId} - UpdateAsyncReq {command?.TrackerId} - {ex.Message}");
        //        result = await ApiResultFailed<bool>.Create(ex.Message);
        //    }

        //    _logger.LogInformation($"RId- {command?.RequestId} - UpdateAsyncReq finished. {command?.TrackerId} - RsCode:{result?.RsCode}");

        //    return result;
        //}
        public async Task<bool> RestoreInprogressAsyncs(RestoreAsyncRequestCommand command)
        {
            _logger.LogDebug($"Try to restore Asyncs for node: {command.AsyncQAddress}.");

            bool result = false;
            try
            {
                var asyncs = _commandRepository.GetByNodeAddressAsync(command.AsyncQAddress).Where(a => a.State == 3).ToList();
                if (!asyncs.Any())
                    _logger.LogInformation("NothingFind to restore.");
                else
                {
                    asyncs.Where(a => a.LastTryTime <= command.UptimeDate)
                        .ToList()
                        .ForEach(x => x.State = 2);

                    await _commandRepository.Update();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {command?.RequestId} - restore Asyncs {command?.AsyncQAddress} - {ex.Message}");
                result = false;
            }
            _logger.LogDebug($"RId- {command?.RequestId} - restore Asyncs finished. {command?.AsyncQAddress} - RsCode:{result}");

            return result;

        }
        #region PrivateMethods
        private AsyncRequestDTO ExtractAsDto(AddAsyncRequestCommand model)
        {
            if (model == null)
                return null;

            return new AsyncRequestDTO
            {
                TrackerId = model.TrackerId,
                TransactionIds = model.TransactionIds,
                ModuleApiId = model.ModuleApiId,
                RequestId = model.RequestId,
                CallbackUrl = model.CallbackUrl,
                ClientId = model.ClientId,
                RegistrationDate = model.RegistrationDate,
                State = model.State,
                RequestZone = model.RequestZone
            };
        }

        private async Task<bool> Update(UpdateAsyncRequestCommand command)
        {
            var dbModel = await _commandRepository.GetByTrackerIdAsync(command.TrackerId);
            if (dbModel == null)
                return false;

            dbModel.State = command.State;
            dbModel.CompleteDate = command.CompleteDate;

            await _commandRepository.Update();
            return true;
        }
        #endregion
    }
}

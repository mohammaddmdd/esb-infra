using Mediator.In.Satna.TransferSatna.GetSamCodeWithBranch.Helper;
using Mediator.In.Satna.TransferSatna.GetSamCodeWithBranch.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Satna.TransferSatna.GetSamCodeWithBranch
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var branchCode = CommonHelper.GetCoreConfigModel(dispatcherMessage, logger);
                dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.CreateGetSamCodeWithBranch(branchCode).ToSafeJson().ConvertToBytes();
                logger.LogInformation("Api/GetSamCodeWithBranch called");
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "InflowUnHandledExc");
                throw new MediatorException("InflowUnHandledExc", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModelGetSamCodeWithBranch>();
                if (responseModel != null && responseModel.IsSuccess && responseModel.ResultData != null)
                {
                    dispatcherMessage.SetExtraValue("SamCode", responseModel.ResultData.SamCode);
                }
                else
                {
                    logger.LogInformation("GetSamCodeWithBranch is unSuccess");
                    dispatcherMessage.FlowState = false;
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "OutflowUnHandledExc");
                throw new MediatorException("OutflowUnHandledExc", 0);
            }
        }
    }
}
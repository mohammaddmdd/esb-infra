using Mediator.In.Sayah.AddAccountOwnerV2.GetCustomerDepositsInfoByNationalCode.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Sayah.AddAccountOwnerV2.GetCustomerDepositsInfoByNationalCode
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                dispatcherMessage.SecondaryBodyBytes = GetCustomerDepositsInfoOutputRequestModel.CreateGetCustomerDepositsInfoRequestModel(inputRequest).ToSafeJson().ConvertToBytes();
                logger.LogInformation("Api/GetCustomerDepositsInfoByNationalCode called");

                dispatcherMessage.RequestHeaders.TryAdd("UseCache", new string[] { "1" });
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
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<GetCustomerDepositsInfoResponseModel> ();
                if (responseModel != null && responseModel.IsSuccess && responseModel.ResultData != null && !string.IsNullOrEmpty(responseModel.ResultData.CustomerNumber))
                {
                    dispatcherMessage.SetExtraValue("CustomerNumber", responseModel.ResultData.CustomerNumber);
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(1678);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    logger.LogInformation("GetCustomerDepositsInfoByNationalCode is UnSuccess");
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
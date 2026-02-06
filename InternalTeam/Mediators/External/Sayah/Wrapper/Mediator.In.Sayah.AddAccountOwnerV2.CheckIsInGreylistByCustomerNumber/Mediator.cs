using Mediator.In.Sayah.AddAccountOwnerV2.CheckIsInGreylistByCustomerNumber.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Sayah.AddAccountOwnerV2.CheckIsInGreylistByCustomerNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var customerNumber = dispatcherMessage.GetExtraValue<string>("CustomerNumber");

                dispatcherMessage.SecondaryBodyBytes = CheckIsInGreylistOutputRequestModel.CreateCheckIsInGreylistRequestModel(customerNumber).ToSafeJson().ConvertToBytes();
                logger.LogInformation("Api/CheckIsInGreylistByCustomerNumber called");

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
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var nationalCode = !string.IsNullOrEmpty(inputRequestModel.Customer.NationalCd) ? inputRequestModel.Customer.NationalCd : inputRequestModel.Customer.LegalId;
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<CheckIsInGreylistResponseModel>();
                if (responseModel != null && responseModel.IsSuccess && responseModel.ResultData != null && responseModel.ResultData.IsInList)
                {
                    var message = await requestManager.GetResultMessageByRsCode(5120);
                    message.FaMessage = string.Format(message.FaMessage, nationalCode);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    logger.LogInformation("CheckIsInGreylistByCustomerNumber is Success");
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

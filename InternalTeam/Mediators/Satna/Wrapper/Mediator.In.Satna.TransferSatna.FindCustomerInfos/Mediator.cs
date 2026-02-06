using Mediator.In.Satna.TransferSatna.FindCustomerInfos.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Satna.TransferSatna.FindCustomerInfos
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var customernumber = dispatcherMessage.GetExtraValue<string>("CUSTOMERNUMBER");
                dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.CreateSearchCustomerByNumber(customernumber).ToSafeJson().ConvertToBytes();
                logger.LogInformation("Api/SearchCustomerByNumber called");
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
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<TransferSatnaRequest>();

                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModelSearchCustomerByNumber>();
                if (responseModel != null && responseModel.IsSuccess && responseModel.ResultData != null)
                {
                    dispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.IN.SATNA.TRANSFERSATNA.FINDCUSTOMERINFOS", dispatcherMessage.EndPointResponse.ToSafeString());
                    inputRequest.SenderNationalCode = string.IsNullOrEmpty(inputRequest.SenderNationalCode) ? responseModel.ResultData.NationalCode : inputRequest.SenderNationalCode;
                    inputRequest.SenderPostalCode = string.IsNullOrEmpty(inputRequest.SenderPostalCode) ? responseModel.ResultData.PostalCode : inputRequest.SenderPostalCode;
                    inputRequest.SenderShahabCode = string.IsNullOrEmpty(inputRequest.SenderShahabCode) ? responseModel.ResultData.Shahab : inputRequest.SenderShahabCode;
                    inputRequest.RecieverLastname = string.IsNullOrEmpty(inputRequest.RecieverLastname) ?  responseModel.ResultData.LastName : inputRequest.RecieverLastname;
                    inputRequest.RecieverName =     string.IsNullOrEmpty(inputRequest.RecieverName) ? responseModel.ResultData.Name : inputRequest.RecieverName;
                    dispatcherMessage.SetExtraValue("RESPONSE_MEDIATOR.IN.SATNA.TRANSFERSATNA.FINDCUSTOMERINFOS", inputRequest.ToSafeJson());
                }
                else
                {
                    logger.LogInformation("SearchCustomerByNumber is unSuccess");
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
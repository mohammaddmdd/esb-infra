using Mediator.In.Charging.ReserveTransaction.Helpers;
using Mediator.In.Charging.ReserveTransaction.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Charging.ReserveTransaction
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                
                Helper.AddTokenToHeader(dispatcherMessage);

                var outputModel = OutputRequestModel.Create(inputRequestModel, dispatcherMessage);
                await Helper.AddTransaction(dispatcherMessage, outputModel);

                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.Irreversible = true;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                if (responseModel.Error == "Forbidden")
                {
                    await cacheService.DeleteKey("BillChargeToken:" + dispatcherMessage.ApiOptions["BillChargeUsername"]);

                    //return to this mediator after executing GetToken
                    dispatcherMessage.CallBackMediator = dispatcherMessage.GetMediatorName();
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.BillCharge.GetToken");
                    return;
                }
                var message = await requestManager.GetThirdPartyResultMessages("BillCharge", responseModel?.RsCode);
                responseModel.Guid = dispatcherMessage.GetExtraValue<string>("guid");

                if (message.RsCode != 1)
                    message.FaMessage = responseModel.Error;

                dispatcherMessage.EndPointResponse = message.RsCode == 1 ? ResultModel.Create(message, responseModel) : ResultModel.Create(message);
                dispatcherMessage.ContentType = "application/json";

                Helper.UpdateTransaction(dispatcherMessage, responseModel, message);
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}

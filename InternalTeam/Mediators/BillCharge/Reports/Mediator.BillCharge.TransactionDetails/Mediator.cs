using Mediator.BillCharge.TransactionDetails.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Security.Policy;
using System.Threading.Tasks;

namespace Mediator.BillCharge.TransactionDetails
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var extravalue = dispatcherMessage.GetExtraValue<string>($"REQUEST-MEDIATOR.BILLCHARGE.TRANSACTIONDETAILS");
                InputRequestModel inputRequest;
                if (string.IsNullOrEmpty(extravalue))
                    inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                else
                    inputRequest = extravalue.JsonDeserialize<InputRequestModel>();


                var billToken = dispatcherMessage.GetExtraValue<string>("BillChargeToken");
                if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                    dispatcherMessage.RequestHeaders.Add("Authorization", new[] { billToken });
                else
                    dispatcherMessage.RequestHeaders["Authorization"] = new[] { billToken };

                var guid = DateTime.Now.ToString("yyyyMMddHHmmssfff") + Guid.NewGuid().ToString().Replace("-", "");

                var username = await requestManager.GetMediatorServiceOption("BillChargeUsername");
                guid = username  + guid;

                var sender = dispatcherMessage.StaticValues["BillChargeSender"];

                dispatcherMessage.SecondaryBodyBytes = new OutputRequestModel()
                {
                    Guid = guid,
                    Sender = sender,
                    OrigGuid = username + inputRequest.Guid,

                }.ToJson().ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("UnhandledInflowExc", ex);
                throw new MediatorException("UnhandledInflowExc", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                var message = await requestManager.GetThirdPartyResultMessages("BillCharge", response?.RsCode.ToSafeString());

                if (response.Error == "Forbidden")
                {
                    await cacheService.DeleteKey("BillChargeToken:" + await requestManager.GetMediatorServiceOption("BillChargeUsername"));
                    //return to previous mediator 
                    dispatcherMessage.CallBackMediator = dispatcherMessage.GetMediatorName();
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.BillCharge.GetToken");
                    return;
                }

                if (message.RsCode == 1)
                    dispatcherMessage.EndPointResponse = await ResultModel.Create(message, requestManager, response);
                else
                {
                    message.FaMessage = string.IsNullOrEmpty(response.Error) ? message.FaMessage : response.Error;
                    dispatcherMessage.EndPointResponse = await ResultModel.Create(message, requestManager, null);
                }

                dispatcherMessage.ContentType = "application/json";

            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("UnhandledOutflowExc", ex);
                throw new MediatorException("UnhandledOutflowExc", 0);
            }
        }
    }
}

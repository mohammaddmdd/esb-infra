using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Linq;

namespace Mediator.Charging.InquiryTransaction
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var mediatorOptions = dispatcherMessage.ApiOptions;
                var userName = mediatorOptions["BillChargeUsername"];

                var requeststr = dispatcherMessage.GetExtraValue<string>(dispatcherMessage.GetMediatorName());
                var requestContent = string.IsNullOrWhiteSpace(requeststr) ? Encoding.UTF8.GetString(dispatcherMessage.BodyBytes) : requeststr;
                var reqModel = requestContent.JsonDeserialize<RequestModel>();

                if (reqModel.ChargeAmt == 0)
                    throw new MediatorException("Invalid ChargeAmt.", 1038);

                if (reqModel.ChargeCount < 1)
                    throw new MediatorException("Invalid ChargeCount", 1038);

                //until development compeleted
                //var client = await requestManager.GetClientByApiKeyAsync(dispatcherMessage.ApiKey);
                //var sender = dispatcherMessage.Client.CIFNickname;
                //var sender = dispatcherMessage.StaticValues["BillChargeSender"];
                string sender;

                if (!dispatcherMessage.StaticValues.Any(x => x.Key == "BillChargeSender"))
                {
                    logger.LogWarning("BillChargeSenderNotSet.UseCIFNickName");
                    sender = dispatcherMessage.Client.CIFNickname;
                }
                else
                    sender = dispatcherMessage.StaticValues["BillChargeSender"];

                if (string.IsNullOrWhiteSpace(sender) || sender.Length != 6)
                    throw new MediatorException("Sender is not correctly setted in client.CIFNickname", 1015);

                var guid = string.IsNullOrWhiteSpace(reqModel.ClientGuid) ?
                    DateTime.Now.ToString("yyyyMMddHHmmssfff") + Guid.NewGuid().ToString().Replace("-", "") :
                    reqModel.ClientGuid;

                dispatcherMessage.SetExtraValue("guid", guid);
                reqModel.Guid = userName + guid;
                reqModel.Sender = sender;

                // hard Code in Document
                reqModel.ProductId = "02";

                var billToken = dispatcherMessage.GetExtraValue<string>("BillChargeToken");
                if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                    dispatcherMessage.RequestHeaders.Add("Authorization", new[] { billToken });
                else
                    dispatcherMessage.RequestHeaders["Authorization"] = new[] { billToken };

                dispatcherMessage.SetExtraValue("Inquiry", reqModel);
                var req = reqModel.ToJson();
                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(req);
                dispatcherMessage.EndPointModel.MethodName = "";
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var endPointResponse = dispatcherMessage.EndPointResponse;
            string result;
            if (string.IsNullOrWhiteSpace(endPointResponse))
            {
                var message = await requestManager.GetResultMessageByRsCode(1197);
                result = new FaildeResultModel().Set(message).ToJson();
                dispatcherMessage.FlowState = false;
            }
            else
            {
                try
                {
                    var model = endPointResponse.JsonDeserialize<ResponseModel>();
                    if (model.Error == "Forbidden")
                    {
                        await cacheService.DeleteKey("BillChargeToken:" + await requestManager.GetMediatorServiceOption("BillChargeUsername"));

                        //return to previous mediator 
                        dispatcherMessage.CallBackMediator = dispatcherMessage.GetMediatorName();
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.BillCharge.GetToken");
                        return;
                    }
                    var message = await requestManager.GetThirdPartyResultMessages("BillCharge", model?.RsCode);

                    if (model.RsCode == "2")
                        message.FaMessage = model.Error;

                    model.Guid = dispatcherMessage.GetExtraValue<string>("guid");
                    result = message.RsCode == 1 ? new SuccessResult().Set(message, model).ToJson() : new FaildeResultModel().Set(message).ToJson();
                    dispatcherMessage.FlowState = message.RsCode == 1;
                    var request = dispatcherMessage.GetExtraValue<RequestModel>("Inquiry");
                    request.ProductItems = model.ProductItems;
                    dispatcherMessage.SetExtraValue("MEDIATOR.CHARGING.PURCHASETRANSACTION", request.ToJson());
                }
                catch (Exception ex)
                {
                    logger.MediatorOutFlowCatch(ex.Message, ex);
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    result = new FaildeResultModel().Set(message).ToJson();
                    dispatcherMessage.FlowState = false;
                }
            }
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/json";

        }
    }
}

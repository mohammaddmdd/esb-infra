using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Linq;

namespace Mediator.BillCharge.InquiryWithChangeBillStatus
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestItem = requestContent.JsonDeserialize<InquiryWithChangeBillStatusRequest>();

                var billToken = dispatcherMessage.GetExtraValue<string>("BillChargeToken");
                if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                    dispatcherMessage.RequestHeaders.Add("Authorization", new[] { billToken });
                else
                    dispatcherMessage.RequestHeaders["Authorization"] = new[] { billToken };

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

                string guid = DateTime.Now.ToString("yyyyMMddHHmmssfff") + Guid.NewGuid();
                dispatcherMessage.SetExtraValue("guid", guid);

                var request = new
                {
                    ProductId = "01",
                    Sender = sender,
                    Guid = await requestManager.GetMediatorServiceOption("BillChargeUsername") + guid,
                    requestItem.BillId,
                    requestItem.PaymentId
                }.ToJson();
                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(request);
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
            var responseItem = endPointResponse.JsonDeserialize<InquiryWithChangeBillStatusResponse>();
            if (responseItem.Error == "Forbidden")
            {
                await cacheService.DeleteKey("BillChargeToken:" + await requestManager.GetMediatorServiceOption("BillChargeUsername"));

                //return to previous mediator 
                dispatcherMessage.CallBackMediator = dispatcherMessage.GetMediatorName();
                dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.BillCharge.GetToken");
                return;
            }
            var guid = dispatcherMessage.GetExtraValue<string>("guid");

            var message = await requestManager.GetThirdPartyResultMessages("BillCharge", responseItem?.RsCode);
            var rsCode = message.RsCode;
            object resultData;
            switch (responseItem.RsCode)
            {
                case "1":
                    resultData = new
                    {
                        Guid = guid,
                        responseItem.Amount,
                        responseItem.BillId,
                        responseItem.PaymentId,
                        responseItem.Period,
                        responseItem.OrganizationType,
                        responseItem.FileNumber,
                        responseItem.CompanyCode,
                        responseItem.CompanyName,
                        responseItem.CompanyNameEn
                    };
                    rsCode = 1661;
                    break;
                case "0":
                    resultData = new
                    {
                        Guid = guid,
                        //responseItem.RsCode,
                        responseItem.Error,
                        responseItem.Amount,
                        responseItem.PaymentId,
                        responseItem.Period,
                        responseItem.CompanyNameEn,
                        responseItem.OrganizationType,
                        responseItem.CompanyName,
                        responseItem.TerminalType,
                        responseItem.BillId,
                        responseItem.ReceivedDt,
                        responseItem.PAN,
                        responseItem.FileNumber,
                        responseItem.CompanyCode,
                        responseItem.ReferenceNo,
                        responseItem.TraceNo,
                        //responseItem.BranchIndex
                    };
                    rsCode = 40;
                    break;
                default:
                    resultData = new
                    {
                        Guid = guid
                    };
                    break;
            }

            var resultMessage = await requestManager.GetResultMessageByRsCode(rsCode);
            var resultResponse = new
            {
                IsSuccess = (responseItem.RsCode == "0" || responseItem.RsCode == "6"),
                Message = resultMessage.FaMessage,//(responseItem.Error == "null" || string.IsNullOrWhiteSpace(responseItem.Error)) ? resultMessage.FaMessage : responseItem.Error,
                RsCode = rsCode,
                ResultData = resultData

            }.ToJson();


            dispatcherMessage.EndPointResponse = resultResponse;
            dispatcherMessage.ContentType = "application/json";
        }
    }
}

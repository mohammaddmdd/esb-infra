using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Linq;

namespace Mediator.BillCharge.TransactionReport
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var mediatorOptions = dispatcherMessage.ApiOptions;
                //var username = mediatorOptions["BillChargeUsername"];
                var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestItem = requestContent.JsonDeserialize<RequestModel>();

                var billChargeToken = dispatcherMessage.GetExtraValue<string>("BillChargeToken");
                if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                    dispatcherMessage.RequestHeaders.Add("Authorization", new[] { billChargeToken });
                else
                    dispatcherMessage.RequestHeaders["Authorization"] = new[] { billChargeToken };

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

                var guid = string.IsNullOrWhiteSpace(requestItem.Guid) ?
                    DateTime.Now.ToString("yyyyMMddHHmmssfff") + Guid.NewGuid().ToString().Replace("-", "") :
                    requestItem.Guid;

                dispatcherMessage.SetExtraValue("guid", guid);
                var request = new
                {
                    Guid = await requestManager.GetMediatorServiceOption("BillChargeUsername") + guid,
                    Sender = sender,
                    requestItem.ProductIdList,
                    requestItem.Type,
                    requestItem.PAN,
                    requestItem.FromDate,
                    requestItem.ToDate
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
            var guid = dispatcherMessage.GetExtraValue<string>("guid");
            if (string.IsNullOrEmpty(endPointResponse))
            {
                var message = await requestManager.GetResultMessageByRsCode(1197);
                throw new MediatorException(message.FaMessage, message.RsCode);
            }

            var responseItem = endPointResponse.JsonDeserialize<ResponseModel>();
            if (responseItem.Error == "Forbidden")
            {
                await cacheService.DeleteKey("BillChargeToken");
                //return to previous mediator 
                dispatcherMessage.MediatorIndex--;
                return;
            }
            var messageNew = await requestManager.GetThirdPartyResultMessages("BillCharge", responseItem?.RsCode);
            var rsCode = messageNew.RsCode;

            object resultData;
            if (rsCode == 1)
            {
                resultData = new
                {
                    responseItem.PAN,
                    responseItem.TraceNo,
                    responseItem.ReferenceNo,
                    responseItem.TerminalType,
                    responseItem.Type,
                    responseItem.RsCode,
                    responseItem.Amount,
                    responseItem.BillId,
                    responseItem.PaymentId,
                    responseItem.FileNumber,
                    responseItem.Period,
                    responseItem.OrganizationType,
                    responseItem.CompanyCode,
                    responseItem.ChargeCount,
                    responseItem.RequestDate,
                    responseItem.RequestTime,
                    responseItem.Product,
                    responseItem.ChargeAmt,
                    responseItem.ProductItems,
                    Guid = guid,
                    responseItem.PhoneNum
                };
            }
            else
            {
                resultData = new
                {
                    Guid = guid
                };
            }

            var resultMessage = await requestManager.GetResultMessageByRsCode(rsCode);
            var resultResponse = new
            {
                IsSuccess = rsCode == 1,
                Message = resultMessage.FaMessage,
                RsCode = rsCode,
                ResultData = resultData
            }.ToJson();

            dispatcherMessage.FlowState = rsCode == 1;
            dispatcherMessage.EndPointResponse = resultResponse;
            dispatcherMessage.ContentType = "application/json";
        }
    }
}

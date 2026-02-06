using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Globalization;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Linq;

namespace Mediator.Charging.ReverseTransaction
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var reqModel = requestContent.JsonDeserialize<RequestModel>();

                //until development compeleted
                //var client = await requestManager.GetClientByApiKeyAsync(dispatcherMessage.ApiKey);
                // var sender = dispatcherMessage.Client.CIFNickname;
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

                var guid = string.IsNullOrEmpty(reqModel.ClientGuid) ? reqModel.Guid : reqModel.ClientGuid;
                if (string.IsNullOrWhiteSpace(guid))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    throw new MediatorException(message.FaMessage, message.RsCode);
                }

                reqModel.Guid = await requestManager.GetMediatorServiceOption("BillChargeUsername") + guid;
                reqModel.Sender = sender;
                dispatcherMessage.SetExtraValue("guid", guid);
                // hard Code in Document
                reqModel.ProductId = "02";
                reqModel.RequestDate = GetPersianDate();
                reqModel.RequestTime = GetTimeNowFormat();

                var billToken = dispatcherMessage.GetExtraValue<string>("BillChargeToken");
                if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                    dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { billToken });
                else
                    dispatcherMessage.RequestHeaders["Authorization"] = new string[] { billToken };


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
            }
            else
            {
                try
                {
                    var model = endPointResponse.JsonDeserialize<ResponseModel>();
                    if (model.Error == "Forbidden")
                    {
                        await cacheService.DeleteKey("BillChargeToken:" + await requestManager.GetMediatorServiceOption("BillChargeUsername"));

                        dispatcherMessage.CallBackMediator = dispatcherMessage.GetMediatorName();
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.BillCharge.GetToken");
                        return;
                    }
                    model.Guid = dispatcherMessage.GetExtraValue<string>("guid");
                    var message = await requestManager.GetThirdPartyResultMessages("BillCharge", model?.RsCode);

                    if (model.RsCode == "2")
                        message.FaMessage = model.Error;

                    result = message.RsCode == 1 ? new SuccessResult().Set(message, model).ToJson() : new FaildeResultModel().Set(message).ToJson();

                    var transactionObj = new ChargingTransaction
                    {
                        Guid = model.Guid,
                        Message = string.IsNullOrEmpty(model.Error) ? message.FaMessage : model.Error,
                        ErrorCode = model?.RsCode,
                        IsSuccess = message.RsCode == 1
                    };
                    var transaction = new Transaction<ChargingTransaction>(null, dispatcherMessage.ClientId, transactionObj, TransactionKind.ComprehensiveChargePaymentReverse)
                    {
                        RsCode = message.RsCode,
                        ExtraData = model.Guid
                    };
                    dispatcherMessage.Transactions.Add(transaction);
                }
                catch (Exception ex)
                {
                    logger.MediatorOutFlowCatch(ex.Message, ex);
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    result = new FaildeResultModel().Set(message).ToJson();
                }
            }
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/json";
        }
        private string GetPersianDate()
        {
            var d = DateTime.Now;
            var pc = new PersianCalendar();
            return $"{pc.GetYear(d):0000}{pc.GetMonth(d):00}{pc.GetDayOfMonth(d):00}";
        }
        private string GetTimeNowFormat()
        {
            var t = DateTime.Now;
            return $"{t.Hour:00}{t.Minute:00}{t.Second:00}";
        }
    }
}

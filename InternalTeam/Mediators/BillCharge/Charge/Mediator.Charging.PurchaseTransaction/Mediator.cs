using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Collections.Generic;
using System.Globalization;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Charging.PurchaseTransaction
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requeststr = dispatcherMessage.GetExtraValue<string>(dispatcherMessage.GetMediatorName());
                var requestContent = string.IsNullOrWhiteSpace(requeststr) ? Encoding.UTF8.GetString(dispatcherMessage.BodyBytes) : requeststr;
                var reqModel = requestContent.JsonDeserialize<RequestModel>();
                if (!string.IsNullOrEmpty(reqModel.TerminalId) && !IsDigit(reqModel.TerminalId))
                    throw new MediatorException("اطلاعات ورودی اشتباه است	", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "TerminalId" } });

                if (reqModel.ChargeCount < 1)
                    throw new MediatorException("Invalid ChargeCount", 1038);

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

                string guid;

                if (dispatcherMessage.GetExtraValues().ContainsKey("guid"))
                    guid = dispatcherMessage.GetExtraValue<string>("guid");
                else if (string.IsNullOrWhiteSpace(reqModel.ClientGuid))
                    guid = DateTime.Now.ToString("yyyyMMddHHmmssfff") + Guid.NewGuid().ToString().Replace("-", "");
                else
                    guid = reqModel.ClientGuid;

                if (!dispatcherMessage.GetExtraValues().ContainsKey("guid"))
                    dispatcherMessage.SetExtraValue("guid", guid);

                reqModel.Guid = await requestManager.GetMediatorServiceOption("BillChargeUsername") + guid;
                reqModel.Sender = sender;

                if (string.IsNullOrWhiteSpace(reqModel.Guid))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    throw new MediatorException(message.FaMessage, message.RsCode);
                }

                var getTran = await dispatcherMessage.GetTransactionId();
                if (!getTran.IsSuccess)
                    throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);

                // hard Code in Document
                reqModel.ProductId = "02";
                reqModel.RequestDate = GetPersianDate();
                reqModel.RequestTime = GetTimeNowFormat();
                reqModel.TraceNo = string.IsNullOrWhiteSpace(reqModel.TraceNo) ? (await cacheService.GetSequenceNumber()).ToString() : reqModel.TraceNo;
                reqModel.ReferenceNo = string.IsNullOrWhiteSpace(reqModel.ReferenceNo) ? (await requestManager.GetRefNumber()).ToString() : reqModel.ReferenceNo;

                var billToken = dispatcherMessage.GetExtraValue<string>("BillChargeToken");
                if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                    dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { billToken });
                else
                    dispatcherMessage.RequestHeaders["Authorization"] = new string[] { billToken };

                var req = reqModel.ToJson();
                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(req);
                dispatcherMessage.EndPointModel.MethodName = "";
                dispatcherMessage.ContentType = "application/json";

                var transactionObj = new ChargingTransaction
                {
                    TransactionId = getTran.TransactionId,
                    TraceNo = reqModel.TraceNo,
                    ReferenceNo = reqModel.ReferenceNo,
                    Guid = guid,
                    ProductId = 2,
                    ProductItems = reqModel.ProductItems,
                    CompanyCode = reqModel.CompanyCode,
                    ChargeCount = reqModel.ChargeCount,
                    ChargeAmt = reqModel.ChargeAmt,
                    PAN = reqModel.PAN,
                    BranchIndex = reqModel.BranchIndex,
                    RegionIndex = reqModel.RegionIndex,
                    RequestDate = reqModel.RequestDate,
                    RequestTime = reqModel.RequestTime,
                    TerminalType = reqModel.TerminalType,
                    jwtToken = billToken,
                    TerminalId = reqModel.TerminalId
                };

                var transaction = new Transaction<ChargingTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.ComprehensiveChargePayment);
                dispatcherMessage.Transactions.Add(transaction);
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
            Message message;
            try
            {
                var model = endPointResponse.JsonDeserialize<ResponseModel>();
                if (model.Error == "Forbidden")
                {
                    await cacheService.DeleteKey("BillChargeToken:" + await requestManager.GetMediatorServiceOption("BillChargeUsername"));

                    //return to this mediator after executing GetToken
                    dispatcherMessage.CallBackMediator = dispatcherMessage.GetMediatorName();
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.BillCharge.GetToken");
                    return;
                }
                message = await requestManager.GetThirdPartyResultMessages("BillCharge", model?.RsCode);
                model.Guid = dispatcherMessage.GetExtraValue<string>("guid");

                if (model.RsCode == "2")
                    message.FaMessage = model.Error;

                result = message.RsCode == 1 ? new SuccessResult().Set(message, model).ToJson() : new FaildeResultModel().Set(message).ToJson();

                //Complete Transaction Object
                var lastTran = dispatcherMessage.Transactions.Last();
                var tranObj = (ChargingTransaction)lastTran.TransactionObject;
                lastTran.RsCode = message.RsCode;
                tranObj.IsSuccess = message.RsCode == 1;
                tranObj.ErrorCode = model?.RsCode;
                tranObj.Message = model?.Error;
                tranObj.Pin = model.Pin;
                tranObj.SerialNum = model.SerialNum;
                tranObj.ReceivedDt = model.ReceivedDt;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                message = await requestManager.GetResultMessageByRsCode(0);
                result = new FaildeResultModel().Set(message).ToJson();
            }
            dispatcherMessage.FlowState = message.RsCode == 1;
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/json";
        }
        private static string GetPersianDate()
        {
            var d = DateTime.Now;
            var pc = new PersianCalendar();
            return $"{pc.GetYear(d).ToString("0000")}{pc.GetMonth(d).ToString("00")}{pc.GetDayOfMonth(d).ToString("00")}";
        }
        private static string GetTimeNowFormat()
        {
            var t = DateTime.Now;
            return $"{t.Hour.ToString("00")}{t.Minute.ToString("00")}{t.Second.ToString("00")}";
        }

        private bool IsDigit(string value)
        {
            return value.All(char.IsDigit);
        }
    }
}

using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Globalization;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.BillCharge.Purchase
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requeststr = dispatcherMessage.GetExtraValue<string>(dispatcherMessage.GetMediatorName());
                var requestContent = string.IsNullOrWhiteSpace(requeststr) ? dispatcherMessage.BodyBytes.ConvertToString() : requeststr;
                var requestItem = requestContent.JsonDeserialize<PurchaseRequest>();
                if (!string.IsNullOrEmpty(requestItem.TerminalId) && !IsDigit(requestItem.TerminalId))
                    throw new MediatorException("اطلاعات ورودی اشتباه است	", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "TerminalId" } });

                var billToken = dispatcherMessage.GetExtraValue<string>("BillChargeToken");
                if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                    dispatcherMessage.RequestHeaders.Add("Authorization", new[] { billToken });
                else
                    dispatcherMessage.RequestHeaders["Authorization"] = new[] { billToken };

                string sender;
                if (dispatcherMessage.AuthSchema.ToUpper() == "Mediator.Authentication.CIFAuth".ToUpper())
                    sender = await requestManager.GetMediatorServiceOption("CifSender");
                else
                {
                    if (!dispatcherMessage.StaticValues.Any(x => x.Key == "BillChargeSender"))
                    {
                        logger.LogWarning("BillChargeSenderNotSet.UseCIFNickName");
                        sender = dispatcherMessage.Client.CIFNickname;
                    }
                    else
                        sender = dispatcherMessage.StaticValues["BillChargeSender"];
                }
                //var sender = dispatcherMessage.AuthSchema.ToUpper() == "Mediator.Authentication.CIFAuth".ToUpper() ?
                //    await requestManager.GetMediatorServiceOption("CifSender") :
                //   dispatcherMessage.StaticValues["BillChargeSender"];
                // dispatcherMessage.Client.CIFNickname;
                if (string.IsNullOrWhiteSpace(sender) || sender.Length != 6)
                {
                    if (dispatcherMessage.AuthSchema.ToUpper() == "Mediator.Authentication.CIFAuth".ToUpper())
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1015);
                        dispatcherMessage.EndPointResponse = GetCIFBadResponse(message.FaMessage);
                        dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                        dispatcherMessage.FlowState = false;
                        return;
                    }
                    throw new MediatorException("Sender is not correctly setted in client.CIFNickname", 1015);
                }

                requestItem.RequestDate = string.IsNullOrEmpty(requestItem.RequestDate) ? GetPersianDate() : requestItem.RequestDate;
                requestItem.RequestTime = string.IsNullOrEmpty(requestItem.RequestTime)? GetTimeNowFormat() : requestItem.RequestTime;
                requestItem.TraceNo = string.IsNullOrWhiteSpace(requestItem.TraceNo) ? dispatcherMessage.GetExtraValue<string>("TraceNo"): requestItem.TraceNo;
                requestItem.ReferenceNo = string.IsNullOrWhiteSpace(requestItem.ReferenceNo) ? (await cacheService.GetSequenceNumber()).ToString() : requestItem.ReferenceNo;

                requestItem.ClientGuid = string.IsNullOrWhiteSpace(requestItem.ClientGuid)
                    ? DateTime.Now.ToString("yyyyMMddHHmmssfff") + Guid.NewGuid().ToString().Replace("-", "")
                    : requestItem.ClientGuid;

                var guid = dispatcherMessage.GetExtraValues().ContainsKey("guid")
                    ? dispatcherMessage.GetExtraValue<string>("guid")
                    : requestItem.ClientGuid;

                if (!dispatcherMessage.GetExtraValues().ContainsKey("guid"))
                    dispatcherMessage.SetExtraValue("guid", guid);

                dispatcherMessage.SetExtraValue("BillChargeTraceNo", requestItem.TraceNo);

                var getTran = await dispatcherMessage.GetTransactionId();
                if (!getTran.IsSuccess)
                {
                    if (dispatcherMessage.AuthSchema.ToUpper() == "Mediator.Authentication.CIFAuth".ToUpper())
                    {
                        var message = await requestManager.GetResultMessageByRsCode(getTran.RsCode);
                        dispatcherMessage.EndPointResponse = GetCIFBadResponse(message.FaMessage);
                        dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                        dispatcherMessage.FlowState = false;
                        return;
                    }
                    throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);
                }

                var username = await requestManager.GetMediatorServiceOption("BillChargeUsername");
                var request = new
                {
                    Guid = username + guid,
                    Sender = sender,
                    ProductId = "01",
                    requestItem.PaymentId,
                    requestItem.BillId,
                    requestItem.PAN,
                    requestItem.TraceNo,
                    requestItem.ReferenceNo,
                    requestItem.BranchIndex,
                    requestItem.RegionIndex,
                    requestItem.RequestDate,
                    requestItem.RequestTime,
                    requestItem.TerminalType,
                    requestItem.TerminalId,
                    requestItem.Rial
                }.ToJson();

                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(request);
                dispatcherMessage.EndPointModel.MethodName = "";
                dispatcherMessage.ContentType = "application/json";

                var transactionObj = new BillChargeTransaction
                {
                    ProductId = requestItem.ProductId,
                    PaymentId = requestItem.PaymentId,
                    BillId = requestItem.BillId,
                    PAN = requestItem.PAN,
                    TraceNo = requestItem.TraceNo,
                    ReferenceNo = requestItem.ReferenceNo,
                    BranchIndex = requestItem.BranchIndex,
                    RegionIndex = requestItem.RegionIndex,
                    RequestDate = requestItem.RequestDate,
                    RequestTime = requestItem.RequestTime,
                    TerminalType = requestItem.TerminalType,
                    jwtToken = billToken,
                    Guid = guid,
                    TransactionId = getTran.TransactionId,
                    TerminalId = requestItem.TerminalId,
                    Rial = requestItem.Rial
                };

                var transaction = new Transaction<BillChargeTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.ComprehensiveBillPayment);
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
            object resultData = null;
            Message message;
            var endPointResponse = dispatcherMessage.EndPointResponse;
            var guid = dispatcherMessage.GetExtraValue<string>("guid");
            try
            {
                var responseItem = endPointResponse.JsonDeserialize<PurchaseResponse>();
                if (responseItem.Error == "Forbidden")
                {
                    await cacheService.DeleteKey("BillChargeToken:" + await requestManager.GetMediatorServiceOption("BillChargeUsername"));

                    //return to this mediator after executing GetToken
                    dispatcherMessage.CallBackMediator = dispatcherMessage.GetMediatorName();
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.BillCharge.GetToken");
                    return;
                }
                message = await requestManager.GetThirdPartyResultMessages("BillCharge", responseItem?.RsCode);

                if (message.RsCode == 1)
                {
                    responseItem.TraceNo = responseItem.TraceNo.PadLeft(6, '0');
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
                        responseItem.PAN,
                        responseItem.ReferenceNo,
                        responseItem.TraceNo,
                        responseItem.TerminalType,
                        responseItem.ReceivedDt,
                        responseItem.CompanyName,
                        responseItem.CompanyNameEn,
                        responseItem.TerminalId
                    };
                }
                else
                {
                    resultData = new
                    {
                        Guid = guid
                    };
                }
                //Complete Transaction Object
                var lastTran = dispatcherMessage.Transactions.Last();
                var tranObj = (BillChargeTransaction)lastTran.TransactionObject;
                lastTran.RsCode = message.RsCode;
                tranObj.IsSuccess = message.RsCode == 1;
                tranObj.ErrorCode = responseItem?.RsCode;
                tranObj.Message = responseItem.Error;
                tranObj.Amount = responseItem.Amount;
                tranObj.Period = responseItem.Period;
                tranObj.OrganizationType = responseItem.OrganizationType;
                tranObj.FileNumber = responseItem.FileNumber;
                tranObj.CompanyCode = responseItem.CompanyCode;
                tranObj.ReceivedDt = responseItem.ReceivedDt;

                if (responseItem.RsCode == "2")
                    message.FaMessage = responseItem.Error;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                message = await requestManager.GetResultMessageByRsCode(0);
                dispatcherMessage.FlowState = false;
            }

            string resultResponse;

            if (dispatcherMessage.AuthSchema.ToUpper() == "Mediator.Authentication.CIFAuth".ToUpper() && message.RsCode != 1)
            {
                resultResponse = GetCIFBadResponse(message.FaMessage);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
            }
            else
            {
                resultResponse = new
                {
                    IsSuccess = message?.RsCode == 1,
                    Message = message?.FaMessage,
                    message?.RsCode,
                    ResultData = resultData
                }.ToJson();
                dispatcherMessage.ContentType = "application/json";
            }

            dispatcherMessage.FlowState = message?.RsCode == 1;
            dispatcherMessage.EndPointResponse = resultResponse;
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

        private string GetCIFBadResponse(string message)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                           <S:Header>
                              <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdiACN3ZWJsb2dpYy5hcHAuTWVyY2hhbnRXZWJTZXJ2aWNlX2VhcgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADlYxMzk4MTAxOC4zMDAwAAA=</WorkContext>
                           </S:Header>
                           <S:Body>
                              <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                 <faultcode>ns0:Server</faultcode>
                                 <faultstring>com.sepah.entities.model.GateException</faultstring>
                                 <detail>
                                    <ns0:GateException xmlns:ns0=""http://ws.sepah.com/"">
                                       <description>{message}</description>
                                       <errorCode>UNSUCCESSFUL</errorCode>
                                    </ns0:GateException>
                                 </detail>
                              </ns0:Fault>
                           </S:Body>
                        </S:Envelope>";
        }

        private bool IsDigit(string value)
        {
            return value.All(char.IsDigit);
        }
    }
}

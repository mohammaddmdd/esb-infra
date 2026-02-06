using Mediator.BillCharge.Inquiry.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text;

namespace Mediator.BillCharge.Inquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = dispatcherMessage.GetExtraValue<string>("BillPaymentModel");
                requestContent = string.IsNullOrEmpty(requestContent) ? dispatcherMessage.BodyBytes.ConvertToString() : requestContent;

                var requestItem = requestContent.JsonDeserialize<InputRequestModel>();
                dispatcherMessage.SetExtraValue("ShowPaymentDetails", requestItem.PaymentDetails);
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

                var guid = string.IsNullOrWhiteSpace(requestItem.ClientGuid) ?
                    DateTime.Now.ToString("yyyyMMddHHmmssfff") + Guid.NewGuid().ToString().Replace("-", "") :
                    requestItem.ClientGuid;

                dispatcherMessage.SetExtraValue("guid", guid);

                var request = new
                {
                    ProductId = "01",
                    Guid = await requestManager.GetMediatorServiceOption("BillChargeUsername") + guid,
                    Sender = sender,
                    requestItem.BillId,
                    requestItem.PaymentId,
                    requestItem.Rial,
                    requestItem.PaymentDetails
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
            string resultResponse;
            try
            {
                var responseItem = dispatcherMessage.EndPointResponse.JsonDeserialize<InquiryResponse>();
                var guid = dispatcherMessage.GetExtraValue<string>("guid");

                if (responseItem.Error == "Forbidden")
                {
                    await cacheService.DeleteKey("BillChargeToken:" + await requestManager.GetMediatorServiceOption("BillChargeUsername"));
                    //return to previous mediator 
                    dispatcherMessage.CallBackMediator = dispatcherMessage.GetMediatorName();
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.BillCharge.GetToken");
                    return;
                }
                var message = await requestManager.GetThirdPartyResultMessages("BillCharge", responseItem.RsCode);
                var rsCode = message.RsCode;
                Dictionary<string, object> resultData;
                var showPaymentDetails = dispatcherMessage.GetExtraValue<bool>("ShowPaymentDetails");
                switch (responseItem.RsCode)
                {
                    case "0":

                        resultData = new Dictionary<string, object>()
                        {
                            { "Guid", guid },
                            { "Amount", responseItem.Amount },
                            { "BillId", responseItem.BillId },
                            { "PaymentId", responseItem.PaymentId },
                            { "Period", responseItem.Period },
                            { "OrganizationType", responseItem.OrganizationType },
                            { "FileNumber", responseItem.FileNumber },
                            { "CompanyCode", responseItem.CompanyCode },
                            { "CompanyName", responseItem.CompanyName },
                            { "CompanyNameEn", responseItem.CompanyNameEn }
                        };

                        if (!string.IsNullOrEmpty(responseItem.InsuredNameFamily))
                        {
                            resultData.Add("InsuredNameFamily", responseItem.InsuredNameFamily);
                        }
                        if (!string.IsNullOrEmpty(responseItem.HolderNameFamily))
                        {
                            resultData.Add("HolderNameFamily", responseItem.HolderNameFamily);
                        }
                        if (!string.IsNullOrEmpty(responseItem.ReferenceNumber))
                        {
                            resultData.Add("ReferenceNumber", responseItem.ReferenceNumber);
                        }
                        if (!string.IsNullOrEmpty(responseItem.InstallmentDueDate))
                        {
                            resultData.Add("InstallmentDueDate", responseItem.InstallmentDueDate);
                        }
                        if (!string.IsNullOrEmpty(responseItem.InstallmentNo))
                        {
                            resultData.Add("InstallmentNo", responseItem.InstallmentNo);
                        }
                        if (!string.IsNullOrEmpty(responseItem.InstallmentAmount))
                        {
                            resultData.Add("InstallmentAmount", responseItem.InstallmentAmount);
                        }
                        if (!string.IsNullOrEmpty(responseItem.PolicyNumber))
                        {
                            resultData.Add("PolicyNumber", responseItem.PolicyNumber);
                        }
                        if (showPaymentDetails)
                            resultData.Add("PaymentInfos", responseItem.PaymentInfos?.JsonDeserialize<List<object>>());

                        dispatcherMessage.SetExtraValue("ActualAmount", responseItem.Amount);
                        rsCode = 1661;
                        break;
                    case "6":
                        resultData = new Dictionary<string, object>()
                        {
                            { "Guid", guid },
                            { "Amount", responseItem.Amount },
                            { "BillId", responseItem.BillId },//
                            { "PaymentId", responseItem.PaymentId },//
                            { "Period", responseItem.Period },//
                            { "OrganizationType", responseItem.OrganizationType },//
                            { "FileNumber", responseItem.FileNumber },//
                            { "CompanyCode", responseItem.CompanyCode },
                            { "CompanyName", responseItem.CompanyName },//
                            { "CompanyNameEn", responseItem.CompanyNameEn },//
                            { "PAN", responseItem.PAN },
                            { "ReferenceNo", responseItem.ReferenceNo },
                            { "TraceNo", responseItem.TraceNo },
                            { "TerminalType", responseItem.TerminalType },//
                            { "ReceivedDt", responseItem.ReceivedDt },//
                        };
                        if (!string.IsNullOrEmpty(responseItem.RegionIndex))
                        {
                            resultData.Add("RegionIndex", responseItem.RegionIndex);
                        }
                        if (!string.IsNullOrEmpty(responseItem.BranchIndex))
                        {
                            resultData.Add("BranchIndex", responseItem.BranchIndex);
                        }
                        if (!string.IsNullOrEmpty(responseItem.InsuredNameFamily))
                        {
                            resultData.Add("InsuredNameFamily", responseItem.InsuredNameFamily);
                        }
                        if (!string.IsNullOrEmpty(responseItem.HolderNameFamily))
                        {
                            resultData.Add("HolderNameFamily", responseItem.HolderNameFamily);
                        }
                        if (!string.IsNullOrEmpty(responseItem.ReferenceNumber))
                        {
                            resultData.Add("ReferenceNumber", responseItem.ReferenceNumber);
                        }
                        if (!string.IsNullOrEmpty(responseItem.InstallmentDueDate))
                        {
                            resultData.Add("InstallmentDueDate", responseItem.InstallmentDueDate);
                        }
                        if (!string.IsNullOrEmpty(responseItem.InstallmentNo))
                        {
                            resultData.Add("InstallmentNo", responseItem.InstallmentNo);
                        }
                        if (!string.IsNullOrEmpty(responseItem.InstallmentAmount))
                        {
                            resultData.Add("InstallmentAmount", responseItem.InstallmentAmount);
                        }
                        if (!string.IsNullOrEmpty(responseItem.PolicyNumber))
                        {
                            resultData.Add("PolicyNumber", responseItem.PolicyNumber);
                        }
                        if (showPaymentDetails)
                            resultData.Add("PaymentInfos", responseItem.PaymentInfos?.JsonDeserialize<List<object>>());

                        rsCode = 40;
                        break;
                    default:
                        resultData = new Dictionary<string, object>()
                        {
                         { "Guid", guid },
                        };
                        break;
                }

                var resultMessage = await requestManager.GetResultMessageByRsCode(rsCode);

                if (responseItem.RsCode == "2")
                    resultMessage.FaMessage = responseItem.Error;

                if (dispatcherMessage.AuthSchema.ToUpper() == "Mediator.Authentication.CIFAuth".ToUpper() && responseItem.RsCode != "0")
                {
                    resultResponse = GetCIFBadResponse(resultMessage.FaMessage);
                    dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                }
                else
                {
                    resultResponse = new
                    {
                        IsSuccess = responseItem.RsCode == "0" || responseItem.RsCode == "6",
                        Message = resultMessage.FaMessage,
                        RsCode = rsCode,
                        ResultData = resultData
                    }.ToJson();
                    dispatcherMessage.ContentType = "application/json";
                }
                dispatcherMessage.FlowState = responseItem.RsCode == "0";

            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                if (dispatcherMessage.AuthSchema.ToUpper() == "Mediator.Authentication.CIFAuth".ToUpper())
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    resultResponse = GetCIFBadResponse(message.FaMessage);
                    dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                    dispatcherMessage.FlowState = false;
                }
                else
                    throw new MediatorException(ex.Message, 0);
            }
            dispatcherMessage.EndPointResponse = resultResponse;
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
    }
}

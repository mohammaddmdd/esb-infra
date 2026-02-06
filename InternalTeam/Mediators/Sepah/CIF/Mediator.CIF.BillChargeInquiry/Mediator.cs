using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.CIF.BillChargeInquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
                if (IsBadRequest(xmlElement))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    message.EnMessage = "UNSUCCESSFUL";
                    dispatcherMessage.EndPointResponse = FillFaieldTemplateResult(message);
                    dispatcherMessage.ContentType = "application/xml";
                }
                else
                {
                    var billToken = dispatcherMessage.GetExtraValue<string>("BillChargeToken");
                    if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                        dispatcherMessage.RequestHeaders.Add("Authorization", new[] { billToken });
                    else
                        dispatcherMessage.RequestHeaders["Authorization"] = new[] { billToken };

                    //until development compeleted
                    //var client = await requestManager.GetClientByApiKeyAsync(dispatcherMessage.ApiKey);
                    var sender = dispatcherMessage.ApiOptions["CifSender"];
                    if (string.IsNullOrWhiteSpace(sender) || sender.Length != 6)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1015);
                        message.EnMessage = "UNSUCCESSFUL";
                        dispatcherMessage.EndPointResponse = FillFaieldTemplateResult(message);
                        dispatcherMessage.ContentType = "application/xml";
                    }
                    else
                    {

                        string guid = DateTime.Now.ToString("yyyyMMddHHmmssfff") + Guid.NewGuid();
                        dispatcherMessage.SetExtraValue("guid", guid);
                        var request = new
                        {
                            ProductId = "01",
                            Sender = sender,
                            Guid = dispatcherMessage.ApiOptions["BillChargeUsername"] + guid,
                            BillId = xmlElement.GetXmlPropValue("arg1"),
                            PaymentId = xmlElement.GetXmlPropValue("arg2")
                        }.ToJson();
                        dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(request);
                        dispatcherMessage.ContentType = "application/json";
                    }
                }
            }
            catch (MediatorException mex)
            {
                throw mex;
            }

            catch (Exception ex)
            {

                logger.MediatorInFlowCatch("UnhanledInflowException", ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                message.EnMessage = "UNSUCCESSFUL";
                dispatcherMessage.EndPointResponse = FillFaieldTemplateResult(message);
                dispatcherMessage.ContentType = "application/xml";
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string result;
            try
            {
              //  dispatcherMessage.EndPointResponse ="{\n\"Guid\":\"esbfn920200705190457702f8647ef6-fd54-4e68-8159-92009ce9ead8\",\n\"RsCode\":0,\n\"Error\":null,\n\"RegionIndex\":\"69\",\n\"BranchIndex\":\"1426\",\n\"Amount\":\"338000\",\n\"PaymentId\":\"33870540\",\n\"Period\":\"05\",\n\"CompanyNameEn\":null,\n\"OrganizationType\":\"2\",\n\"CompanyName\":\"شرکت توزيع نيروي برق تهران بزرگ کد41\",\n\"TerminalType\":\"59\",\n\"BillId\":\"9491302904126\",\n\"ReceivedDt\":\"2020-07-05 22:10:12\",\n\"PAN\":\"323.50.10068.1\",\n\"FileNumber\":\"94913029\",\n\"CompanyCode\":\"41\",\n\"ReferenceNo\":\"7\",\n\"TraceNo\":\"10288\"\n}\n";
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();

                if (responseModel.Error?.ToLower() == "forbidden")
                {
                    await cacheService.DeleteKey("BillChargeToken:" + await requestManager.GetMediatorServiceOption("BillChargeUsername"));

                    //return to previous mediator 
                    dispatcherMessage.CallBackMediator = dispatcherMessage.GetMediatorName();
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.BillCharge.GetToken");
                    return;
                }

                var message = await requestManager.GetThirdPartyResultMessages("BillCharge", responseModel?.RsCode);

                if (message.RsCode == 1)
                    result = FillSuccessTemplateResult(responseModel);
                else
                {
                    message.EnMessage = "UNSUCCESSFUL";
                    result = FillFaieldTemplateResult(message);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch($@"Exception Message:" + ex.Message + "- Inner Exception:" + ex.InnerException);
                var message = await requestManager.GetResultMessageByRsCode(0);
                result = FillFaieldTemplateResult(message);
            }

            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/xml";
        }
        private bool IsBadRequest(XElement model)
        {
            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg0")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg1")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg2"));
        }

        private string FillSuccessTemplateResult(ResponseModel model)
        {
            string payDate="";
            string payTime="";
            var pan = model.PAN?.Replace(".", "");
            if (DateTime.TryParse(model.ReceivedDt, out var time))
            {
                var persianDateTime = new PersianDateTimeHelper(time);
                payDate = persianDateTime.ToString("yyyyMMdd");
                payTime = persianDateTime.ToString("HHmmss");
            }

            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Header>
                          <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHMABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAqd2VibG9naWMuYXBwLkJpbGxQYXltZW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5NzAyMDkuNDIyABp3ZWJsb2dpYy5hcHAuR0xBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMjE4Ljg3ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzcAI3dlYmxvZ2ljLmFwcC5NZXJjaGFudFdlYlNlcnZpY2VfZWFyAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAOVjEzOTcxMDA1LjEwMDAAAA==</WorkContext>
                       </S:Header>
                       <S:Body>
                          <ns0:inquiryPaidBillResponse xmlns:ns0=""http://ws.sepah.com/"">
                             <return>
                                <accountNumber>{pan}</accountNumber>
                                <accountType>KOOTAH_MODDAT_ABER_BANK</accountType>
                                <acquirerImd>0</acquirerImd>
                                <billId>{model.BillId}</billId>
                                <billType>{GetBillType(model.OrganizationType.ToSafeInt())}</billType>
                                <branchCode>{model.BranchIndex}</branchCode>
                                <cardNumber>{pan.ToSafeLong()}</cardNumber>
                                <companyCode>{model.CompanyCode.ToSafeInt()}</companyCode>
                                <confirmType>STATIC_PIN</confirmType>
                                <coreDate>{payDate}</coreDate>
                                <coreTime>{payTime}</coreTime>
                                <docNumber>{model.ReferenceNo}</docNumber>
                                <gateSequence>0</gateSequence>
                                <gateType>INTRANET</gateType>
                                <issuerImd>0</issuerImd>
                                <terminalNumber></terminalNumber>
                                <merchantCode></merchantCode>
                                <payId>{model.PaymentId}</payId>
                                <traceNumber>{model.TraceNo}</traceNumber>
                                <transactionAmount>{model.Amount}</transactionAmount>
                                <transactionDate>{payDate}</transactionDate>
                                <transactionTime>{payTime}</transactionTime>
                             </return>
                          </ns0:inquiryPaidBillResponse>
                       </S:Body>
                    </S:Envelope>";
        }

        private string FillFaieldTemplateResult(Message message, ResponseModel model = null)
        {
            var exceptionTime = Convert.ToInt32(model?.ReceivedDt.Substring(model.ReceivedDt.LastIndexOf("-") + 1, model.ReceivedDt.Length - model.ReceivedDt.LastIndexOf("-") - 1).Replace(":", "").Replace(".", "")).ToString();
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                            <S:Header>
                               <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdpACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTcxMjE1LjI2MAAA</WorkContext>
                            </S:Header>
                              <S:Body>
                                <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                   <faultcode>ns0:Server</faultcode>
                                   <faultstring>entities.GateException</faultstring>
                                   <detail>
                                      <ns0:GateException xmlns:ns0=""http://ws/"">
                                         <description>{message?.FaMessage ?? ""}</description>
                                         <errorCode>{message.EnMessage}</errorCode>
                                         <errorMessage>{message?.FaMessage ?? ""}</errorMessage>
                                         <exceptionDate>{model?.ReceivedDt?.Substring(0, 10)?.Replace("/", "") ?? DateTime.Now.ToSepahDate()}</exceptionDate>
                                         <exceptionTime>{(exceptionTime == "0" ? DateTime.Now.ToSepahTime() : exceptionTime)}</exceptionTime>
                                         <refId/>
                                      </ns0:GateException>
                                   </detail>
                                </ns0:Fault>
                             </S:Body>
                      </S:Envelope>";
        }

        private static string GetBillType(int billType)
        {
            return BillTypeMappings.TryGetValue(billType, out string mapItem) ? mapItem : "UD";
        }

        private static readonly Dictionary<int, string> BillTypeMappings = new Dictionary<int, string>()
            {
                {1, "AB"},
                {2, "BARGH"},
                {3, "GAZ"},
                {4, "TELEPHONE"},
                {5, "MOBILE"},
                {6, "SHAHRDARI"},
                {7, "SHAHRDARI2"},
                {8, "MALIYAT"},
                {9, "UD"}
            };

    }
}

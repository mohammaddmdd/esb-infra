using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Text;
using System.Globalization;

namespace Mediator.ClientInfo.InquiryAccountTransaction
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));

            if (IsBadRequest(xmlElement))
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                message.EnMessage = "UNSUCCESSFUL";
                dispatcherMessage.EndPointResponse = FailedInputResult(message);
                dispatcherMessage.ContentType = "text/xml";
            }
            else
            {
                var transactionSequence = xmlElement.GetXmlPropValue("transactionSequence");
                var transactionDate = xmlElement.GetXmlPropValue("transactionDate");
                var transactionId = await requestManager.GetTransactionBySequenceDate(transactionSequence, transactionDate);

                if (string.IsNullOrEmpty(transactionId))
                {
                    dispatcherMessage.EndPointResponse = FailedTemplateResult();
                    dispatcherMessage.ContentType = "text/xml";
                }
                else
                {
                    dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(new { TransactionId = transactionId }.ToJson());
                    dispatcherMessage.EndPointModel.MethodName = "";
                    dispatcherMessage.ContentType = "application/json";
                }                
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {                  
            try
            {
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                dispatcherMessage.EndPointResponse = response.IsSuccess ? SuccessTemplateResult() : FailedTemplateResult();
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                dispatcherMessage.FlowState = false;
                dispatcherMessage.EndPointResponse = FailedInputResult();
            }            
            dispatcherMessage.ContentType = "text/xml";
        }
        private bool IsBadRequest(XElement model)
        {
            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("transactionDate")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("transactionSequence")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("transactionTime")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("iban"))||
                   model.GetXmlPropValue("iban").Length!=26 ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("terminalNumber"))||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("isoProcessType")) ||
                   model.GetXmlPropValue("isoProcessType").ToLowerInvariant()!= "fund_transfer" ||
                   !model.GetXmlPropValue("transactionDate").IsPersianDateValid();
        }
        private string SuccessTemplateResult()
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Header>
                             <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHbABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAld2VibG9naWMuYXBwLlBheWFTYXRuYUhvc3RBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcwNzIxLjY4ACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTcxMjE1LjI2MAAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc3ACd3ZWJsb2dpYy5hcHAuVHJhbnNmZXJNYW5hZ2VyQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDIxMC40ODMAAA==</WorkContext>
                       </S:Header>
                       <S:Body>
                          <ns0:inquiryAccountTransactionResponse xmlns:ns0=""http://ws/"">
                            <return>
                                <errorCode>SUCCESSFUL</errorCode>
                            </return>
                          </ns0:inquiryAccountTransactionResponse>
                       </S:Body>
                    </S:Envelope>";
        }
        private string FailedTemplateResult()
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                            <S:Header>
                               <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdpACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTcxMjE1LjI2MAAA</WorkContext>
                            </S:Header>
                              <S:Body>
                               <ns0:inquiryAccountTransactionResponse xmlns:ns0=""http://ws/"">
                                 <return>
                                    <dbSchemaType>GL</dbSchemaType>
                                    <description>اطلاعات مورد نظر پيدا نشد</description>
                                    <errorCode>NOT_EXIST_RECORD_TRANSACTION</errorCode>
                                </return>
                               </ns0:inquiryAccountTransactionResponse>
                             </S:Body>
                      </S:Envelope>";
        }
        private string FailedInputResult(Message model=null)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Header>
                          <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHPABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMjA1LjYyNwAmd2VibG9naWMuYXBwLkFjY291bnRNYW5hZ2VyQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDIxMC45ODMAGndlYmxvZ2ljLmFwcC5HTEFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEyMTguODcALHdlYmxvZ2ljLmFwcC5XZWJTZXJ2aWNlQnJhbmNoR2F0ZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODEyMTIuMzUwACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzkAAA==</WorkContext>
                       </S:Header>
                       <S:Body>
                          <ns0:inquiryAccountTransactionResponse xmlns:ns0=""http://ws/"">
                             <return>
                                <description>{model?.FaMessage}</description>
                                <errorCode>UNSUCCESSFUL</errorCode>
                             </return>
                          </ns0:inquiryAccountTransactionResponse>
                       </S:Body>
                    </S:Envelope>";
        }
    }
}

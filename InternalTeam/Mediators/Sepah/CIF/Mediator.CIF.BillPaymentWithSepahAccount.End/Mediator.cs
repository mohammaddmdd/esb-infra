
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.CIF.BillPaymentWithSepahAccount.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var transaction = dispatcherMessage.Transactions.Last();

                var requestContent = dispatcherMessage.GetExtraValue<string>("BillPaymentResult");
                var model = requestContent.JsonDeserialize<ResponseModel>();

                var coreDate = model.ResponseDateTime.Substring(0, model.ResponseDateTime.IndexOf('-')).Replace("/", "");
                var coreTime = model.ResponseDateTime.Substring(model.ResponseDateTime.LastIndexOf('-') + 1, 8).Replace(":", "").Replace(".", "");

                var refNumber = dispatcherMessage.GetExtraValue<string>("BillChargeTraceNo").ToSafeLong();
                refNumber = refNumber == 0 ? await requestManager.GetRefNumber() : refNumber;

                await requestManager.InsertTransactionMapping(transaction.TransactionId, string.Empty, dispatcherMessage.ClientId, DateTime.Now.GetShamsiDateString().Replace("/", ""), refNumber, refNumber);

                logger.LogInformation($"Try to create MediateInFlow for getSepahReferenceRetrievalNumber. transactionId: {transaction.TransactionId}.");

                await cacheService.SetTransactionId(dispatcherMessage.ClientId + ":" + transaction.TransactionId);

                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                dispatcherMessage.EndPointResponse = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                       <S:Header>
                                                          <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAALYABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMTEyLjYyNgAqd2VibG9naWMuYXBwLkJpbGxQYXltZW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5NzAyMDkuNDIyAB13ZWJsb2dpYy5hcHAuSG9zdHNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNDE3LjUyMgAkd2VibG9naWMuYXBwLk5vdGlmaWNhdGlvbkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEyMTguNTMAGndlYmxvZ2ljLmFwcC5HTEFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEyMTguODcAG3dlYmxvZ2ljLmFwcC5DSUZBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODEzLjU4OQAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc5ACN3ZWJsb2dpYy5hcHAuTWVyY2hhbnRXZWJTZXJ2aWNlX2VhcgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADlYxMzk4MTAxOC4zMDAwAAA=</WorkContext>
                                                       </S:Header>
                                                       <S:Body>
                                                          <ns0:billPaymentWithSepahAccountResponse xmlns:ns0=""http://ws.sepah.com/"">
                                                             <return>
                                                               <actualAmount>{model.ActualAmount}</actualAmount>
                                                               <availableAmount>{model.AvailableAmount}</availableAmount>
                                                               <coreDate>{coreDate}</coreDate>
                                                               <coreTime>{coreTime}</coreTime>
                                                               <traceNumber>{refNumber}</traceNumber>
                                                             </return>
                                                          </ns0:billPaymentWithSepahAccountResponse>
                                                       </S:Body>
                                                    </S:Envelope>";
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
                dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message);
                dispatcherMessage.ContentType = "application/xml";
            }
        }
        private static string FillFailedTemplateResult(Message message)
        {
            var failedXml = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                                        <S:Header>
                                         <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdiACN3ZWJsb2dpYy5hcHAuTWVyY2hhbnRXZWJTZXJ2aWNlX2VhcgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADlYxMzk4MTAxOC4zMDAwAAA=</WorkContext>
                                        </S:Header>
                                    <S:Body>
                                        <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                            <faultcode>ns0:Server</faultcode>
                                            <faultstring>com.sepah.entities.model.GateException</faultstring>
                                            <detail>
                                            <ns0:GateException xmlns:ns0=""http://ws.sepah.com/"">
                                            <description>{message.FaMessage}</description>
                                            <errorCode>UNSUCCESSFUL</errorCode>
                                        </ns0:GateException>
                                     </detail>
                                     </ns0:Fault>
                                    </S:Body>
                                   </S:Envelope>";
            return failedXml;
        }
    }
}



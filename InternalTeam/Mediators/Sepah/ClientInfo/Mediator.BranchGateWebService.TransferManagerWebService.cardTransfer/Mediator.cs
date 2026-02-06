using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.BranchGateWebService.TransferManagerWebService.cardTransfer
{
    public class Mediator : IMediator
    {
        private static readonly PersianCalendar PersianCalendar = new PersianCalendar();
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
                var isValid = await cacheService.ValidateSepahTransactionId(dispatcherMessage.ClientId + ":" + xmlElement.GetXmlPropValue("rrn"), 2);
                if (!isValid)
                    throw new MediatorException("کد مرجع تراکنش صحیح نمی باشد", 0); //TODO sepahException

                if (string.IsNullOrWhiteSpace(xmlElement.GetXmlPropValue("clientIP")))
                    throw new MediatorException("ارسال آی پی کاربر ضروری می باشد", 0); //TODO sepahException

                if (string.IsNullOrWhiteSpace(xmlElement.GetXmlPropValue("clientPhoneNumber")))
                    throw new MediatorException("ارسال شماره موبایل کاربر ضروری می باشد", 0); //TODO sepahException

                //var getTran = await dispatcherMessage.GetTransactionId(null,TransactionState.Unkown);
                //if (!getTran.IsSuccess)
                //    throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);

                var trxId = xmlElement.GetXmlPropValue("rrn");
                var sequenceNumber = xmlElement.GetXmlPropValue("sequence");
                var transactionDate = xmlElement.GetXmlPropValue("transactionDate");
                if (!await requestManager.InsertTransactionMapping(trxId, sequenceNumber, dispatcherMessage.ClientId, transactionDate))
                {
                    logger.DuplicateTransactionDetails($"TransactionId: {trxId}, sequenceNumber: {sequenceNumber}, ClientId: { dispatcherMessage.ClientId},  TransactionDate: {transactionDate}");
                    dispatcherMessage.EndPointResponse = GetBadResponseString("اطلاعات تراکنش تکراری است", 12012);
                    dispatcherMessage.FlowState = false;
                    return;
                }
                dispatcherMessage.SetExtraValue("sequenceNumber", sequenceNumber);

                var requestJson = new
                {
                    MerchantCode = "0",
                    TerminalCode = "0",
                    SourceCardnumber = xmlElement.GetXmlPropValue("sourceCardNumber"),
                    DestinationCardNumber = xmlElement.GetXmlPropValue("destinationCardNumber"),
                    Pin2 = xmlElement.GetXmlPropValue("cardPassword"),
                    Cvv2 = xmlElement.GetXmlPropValue("cvv2"),
                    Terminal = "Internet",
                    AppName = "",
                    ClientEmail = "",
                    ClientIP = xmlElement.GetXmlPropValue("clientIP"),
                    ClientUserAgent = "",
                    ClientDeviceId = xmlElement.GetXmlPropValue("osVersion"),
                    ClientPlatform = xmlElement.GetXmlPropValue("osName"),
                    ClientMobileNumber = xmlElement.GetXmlPropValue("clientPhoneNumber"),
                    TransactionId = xmlElement.GetXmlPropValue("rrn"),
                    DesCardName = xmlElement.GetXmlPropValue("transfereeName"),
                    ExpireYear = xmlElement.GetXmlPropValue("expireDate").Substring(0, 2),
                    ExpireMonth = xmlElement.GetXmlPropValue("expireDate").Substring(2, 2),
                    Amount = xmlElement.GetXmlPropValue("transactionAmount"),
                    AuthorizeRefNumber = 0
                }.ToJson();

                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(requestJson);
                dispatcherMessage.EndPointModel.EndPointUri = dispatcherMessage.EndPointModel.EndPointUri.Trim('/') + "/Api/v1/PaymentServices/TransferCardToCard";
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex, ex.Message);
                dispatcherMessage.EndPointResponse = dispatcherMessage.EndPointResponse = GetBadResponseString(ex.Message, 12012);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                dispatcherMessage.EndPointResponse = dispatcherMessage.EndPointResponse = GetBadResponseString(message.FaMessage, 12012);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var errorCode = 0;
            try
            {
                var responseItem = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseType>();
                errorCode = MapRsCodeToErrorCode(responseItem.RsCode);

                if (!responseItem.IsSuccess)
                {
                    dispatcherMessage.EndPointResponse = GetBadResponseString(responseItem.Message, errorCode);
                    return;
                }
                var sequenceNumber = dispatcherMessage.GetExtraValue<string>("sequenceNumber");
                dispatcherMessage.EndPointResponse = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                   <S:Header>
                                                      <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAANEABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNDMxLjM3MAAmd2VibG9naWMuYXBwLkFjY291bnRNYW5hZ2VyQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDIxMC45ODMAGndlYmxvZ2ljLmFwcC5QR0FwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAVc2guN192Mi4xMS41Xzk4MDgwOF8xACN3ZWJsb2dpYy5hcHAuQ2FyZE1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODE4LjMwNgAad2VibG9naWMuYXBwLkdMQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTIwMS44NQAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDgwOC4zMTAAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk1MDcyNS42MwAnd2VibG9naWMuYXBwLlRyYW5zZmVyTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5NzA4MjUuMjc3ABx3ZWJsb2dpYy5hcHAuQkNNU0FwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5NjEwMTYuMjM4AAA=</WorkContext>
                                                   </S:Header>
                                                   <S:Body>
                                                      <ns0:transferFromSepahCardToShetabCardWithoutCardResponse xmlns:ns0=""http://ws/"">
                                                         <return>
                                                            <affectedAccount></affectedAccount>
                                                            <affectedDestinationAccount></affectedDestinationAccount>
                                                            <authorizationIdentificationResponse>{responseItem.SeqNumber}</authorizationIdentificationResponse>
                                                            <cardHolderConversionRate>1.0</cardHolderConversionRate>
                                                            <cardHolderNonFractionalAmount>0</cardHolderNonFractionalAmount>
                                                            <coreDate>{GetDate(responseItem.TransDate)}</coreDate>
                                                            <coreTime>{responseItem.TransDate.Split(' ')[1].Replace(":", "").Substring(0, 6)}</coreTime>
                                                            <remainderSet>
                                                               <remainders>
                                                                  <nonFractionalRemainder>0</nonFractionalRemainder>
                                                                  <remainderType>ACTUAL_BALANCE</remainderType>
                                                               </remainders>
                                                               <remainders>
                                                                  <nonFractionalRemainder>0</nonFractionalRemainder>
                                                                  <remainderType>AVAILABLE_BALANCE</remainderType>
                                                               </remainders>
                                                            </remainderSet>
                                                            <traceNumber>{sequenceNumber}</traceNumber>
                                                         </return>
                                                      </ns0:transferFromSepahCardToShetabCardWithoutCardResponse>
                                                   </S:Body>
                                                </S:Envelope>";
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex, ex.Message);
                dispatcherMessage.EndPointResponse = GetBadResponseString(ex.Message, errorCode);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("Mediator.BranchGateWebService.TransferManagerWebService.cardTransfer failed.", ex);
                dispatcherMessage.EndPointResponse = GetBadResponseString(ex.Message, errorCode);
            }
            dispatcherMessage.ContentType = "text/xml; charset=utf-8";
        }

        private static int GetDate(string date)
        {
            var transDate = date.Split(' ')[0].Split('/');
            var datetime = new DateTime(transDate[0].ToSafeInt(), transDate[1].ToSafeInt(), transDate[2].ToSafeInt());
            return (PersianCalendar.GetYear(datetime).ToString().PadLeft(2, '0') +
                       PersianCalendar.GetMonth(datetime).ToString().PadLeft(2, '0') +
                       PersianCalendar.GetDayOfMonth(datetime).ToString().PadLeft(2, '0')).ToSafeInt();
        }

        private int MapRsCodeToErrorCode(int rsCode)
        {
            int errorCode;
            switch (rsCode)
            {
                case 0:
                    errorCode = 101999;
                    break;
                case 29:
                    errorCode = 15017;
                    break;
                case 37:
                    errorCode = 15022;
                    break;
                case 30:
                    errorCode = 15029;
                    break;
                case 38:
                    errorCode = 15020;
                    break;
                case 19:
                    errorCode = 15021;
                    break;
                case 11:
                    errorCode = 15025;
                    break;
                case 10:
                    errorCode = 3001;
                    break;
                case 48:
                    errorCode = 8019;
                    break;
                case 26:
                    errorCode = 7001;
                    break;
                case 16:
                    errorCode = 8011;
                    break;
                default:
                    errorCode = 12012;
                    break;
            }
            return errorCode;
        }

        private static string GetBadResponseString(string message, int errorCode)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Header>
                          <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAANEABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNDMxLjM3MAAmd2VibG9naWMuYXBwLkFjY291bnRNYW5hZ2VyQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDIxMC45ODMAGndlYmxvZ2ljLmFwcC5QR0FwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAVc2guN192Mi4xMS41Xzk4MDgwOF8xACN3ZWJsb2dpYy5hcHAuQ2FyZE1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODE4LjMwNgAad2VibG9naWMuYXBwLkdMQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTIwMS44NQAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDgwOC4zMTAAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk1MDcyNS42MwAnd2VibG9naWMuYXBwLlRyYW5zZmVyTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5NzA4MjUuMjc3ABx3ZWJsb2dpYy5hcHAuQkNNU0FwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5NjEwMTYuMjM4AAA=</WorkContext>
                       </S:Header>
                       <S:Body>
                          <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                             <faultcode>ns0:Server</faultcode>
                             <faultstring>entities.GateException</faultstring>
                             <detail>
                                <ns0:GateException xmlns:ns0=""http://ws/"">
                                   <description>{message}</description>
                                   <errorCode>{errorCode}</errorCode>
                                   <errorMessage>{message}</errorMessage>
                                   <exceptionDate>{GetDate(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"))}</exceptionDate>
                                   <exceptionTime>{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss").Split(' ')[1].Replace(":", "").Substring(0, 6)}</exceptionTime>
                                   <refId/>
                                </ns0:GateException>
                             </detail>
                          </ns0:Fault>
                       </S:Body>
                    </S:Envelope>";

        }
    }
}

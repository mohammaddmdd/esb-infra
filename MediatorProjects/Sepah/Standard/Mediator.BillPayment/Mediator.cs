using System;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.BillPayment
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                string requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestItem = requestContents.JsonDeserialize<BillPaymentRequest>();
                var isValid = await cacheService.ValidateSepahTransactionId(dispatcherMessage.ClientId + ":" + requestItem.TransactionId);

                if (!isValid)
                    throw new MediatorException("Invalid transactionId", 1055);

                var requestXml = $@"<?xml version=""1.0"" encoding=""utf-8""?>
                                <soap12:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">
                                <soap12:Body>
                                <BillPayment   xmlns=""http://gateway.fanap.co.ir/"">
                                <merchantCode>0</merchantCode>
                                <invoiceUID>0</invoiceUID>
                                <cardnumber>{requestItem.CardNumber}</cardnumber>
                                <pin2>{requestItem.Pin2}</pin2>
                                <cvv2>{requestItem.Cvv2}</cvv2>
                                <expireMonth>{requestItem.ExpireMonth}</expireMonth>
                                <expireYear>{requestItem.ExpireYear}</expireYear>
                                <clientIP>{requestItem.ClientIP}</clientIP>
                                <billIdentificationArg>{requestItem.BillIdentificationArg}</billIdentificationArg>
                                <paymentIdentificationArg>{requestItem.PaymentIdentificationArg}</paymentIdentificationArg>
                                <email>{requestItem.Email}</email>
                                <mobile>{requestItem.Mobile}</mobile>
                                <loadCard>0</loadCard>
                                <terminal>{requestItem.Terminal}</terminal>
                                <transactionId>{requestItem.TransactionId}</transactionId>
                                <transactionDate></transactionDate>
                                <seqCounter>0</seqCounter>
                                <destCommandID>{requestItem.DestCommandID}</destCommandID>
                                </BillPayment>
                                </soap12:Body>
                                </soap12:Envelope>";

                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(requestXml);
                dispatcherMessage.ContentType = "text/xml";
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
            var response = XmlHelper.CreateInstanceFromXml<BillPaymentResult>(dispatcherMessage.EndPointResponse);
            var message = response.IsSuccess ? await requestManager.GetResultMessageByRsCode(1) :
            await requestManager.GetResultMessageByTitle(response.Result);

            object result = new
            {
                response.IsSuccess,
                message.RsCode,
                Message = message.FaMessage,
                response.RefrenceNumber,
                response.SeqNumber,
                TransactionDate = response.TransDate,
                ErrorMessage = GetErrorMessage(message.RsCode)
            };

            dispatcherMessage.EndPointResponse = result.ToJson();
            dispatcherMessage.ContentType = "application/json";
        }

        private string GetErrorMessage(int EsbRsCode)
        {
            switch (EsbRsCode)
            {
                case 11: return "TRANSACTION_NOT_ALLOWED_FOR_CARD";
                case 1164: return "LIMITATION_COUNT_OF_WITHDRAW";
                case 1165: return "LIMITATION_COUNT_OF_WITHDRAW";
                case 1166: return "LIMITATION_COUNT_OF_WITHDRAW";
                case 1309: return "LIMITATION_COUNT_OF_WITHDRAW";
                case 1383: return "LIMITATION_COUNT_OF_WITHDRAW";
                case 1397: return "LIMITATION_COUNT_OF_WITHDRAW";
                case 1408: return "LIMITATION_COUNT_OF_WITHDRAW";
                case 7: return "CARD_INVALID_REQUEST";
                case 8: return "CARD_INVALID_REQUEST";
                case 14: return "CARD_INVALID_REQUEST";
                case 29: return "CARD_INVALID_REQUEST";
                case 1214: return "CARD_INVALID_REQUEST";
                case 1213: return "CARD_INVALID_REQUEST";
                case 1111: return "CARD_INVALID_CARD_INFO";
                case 1112: return "CARD_INVALID_CARD_INFO";
                case 33: return "INVALID_PARAMETER_BILL_ID";
                case 1049: return "INVALID_PARAMETER_BILL_ID";
                case 1154: return "INVALID_PARAMETER_BILL_ID";
                case 1660: return "INVALID_PARAMETER_BILL_ID";
                case 1063: return "INVALID_PARAMETER_PAY_ID";
                case 41: return "INVALID_PARAMETER_BILL_ID_PAY_ID";
                case 40: return "DUPLICATION_BILL";
                case 1176: return "DUPLICATION_BILL";
                case 26: return "BALANCE_NOT_ENOUGH";
                case 1237: return "BALANCE_NOT_ENOUGH";
                case 10: return "INVALID_PASSWORD";
                case 16: return "INVALID_PASSWORD";
                case 32: return "INVALID_PASSWORD";
                case 1636: return "INVALID_PASSWORD";
                case 1017: return "INVALID_PASSWORD";
                case 1015: return "INVALID_PASSWORD";
                case 1034: return "INVALID_PASSWORD";
                case 27: return "CARD_INVALID_ISSUER";
                case 1150: return "CARD_INACTIVE_ISSUER";
                case 9: return "CARD_STATUS_BLOCKED";
                case 38: return "CARD_EXPIRED";
                case 19: return "CARD_IS_INACTIVE";
                default: return "paynotok";
            }
        }
    }
}

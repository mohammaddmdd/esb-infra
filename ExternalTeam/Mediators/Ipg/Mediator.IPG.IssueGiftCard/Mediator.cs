using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.IPG.IssueGiftCard.Helper;

namespace Mediator.IPG.IssueGiftCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                if (IsBadRequest(requestItem))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        Message = message.FaMessage,

                    }.ToJson();
                }
                var regex = new Regex("<RSAKeyValue><Modulus>(.*)</Modulus>");
                var matchedItem = regex.Match(dispatcherMessage.Client.CryptographyResponsePublicKey);
                requestItem.PublicKey = matchedItem.Groups[1].ToString();

                var getTran = await dispatcherMessage.GetTransactionId(null, TransactionState.Unkown);
                if (!getTran.IsSuccess)
                    throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);

                var requestXml = $@"<?xml version=""1.0"" encoding=""utf-8""?>
                                    <soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
                                      <soap:Body>
                                        <IssueGiftCard xmlns=""http://gateway.fanap.co.ir/"">
                                          <clientMerchID>{requestItem.ClientMerchId}</clientMerchID>
                                          <clientTermID>{requestItem.ClientTermId}</clientTermID>
                                          <track2>{requestItem.Track2}</track2>
                                          <pinBlock>{requestItem.PinBlock}</pinBlock>
                                          <amount>{requestItem.Amount}</amount>
                                          <count>{requestItem.Count}</count>
                                          <kioskOrgId>{requestItem.KioskOrgId}</kioskOrgId>
                                          <branchCode>{requestItem.BranchCode}</branchCode>
                                          <textOnCardCode>{requestItem.TextOnCardCode}</textOnCardCode>
                                          <textOnCard>{requestItem.TextOnCard}</textOnCard>
                                          <publicKey>{requestItem.PublicKey}</publicKey>
                                          <clientIP>{requestItem.ClientIP}</clientIP>
                                          <terminal>{requestItem.Terminal}</terminal>
                                         <transactionId>{getTran.RequestTransactionId}</transactionId>
                                        </IssueGiftCard>
                                      </soap:Body>
                                    </soap:Envelope>";
                HeadersHelper.AddHeader(dispatcherMessage, "RequestGUID", dispatcherMessage.RequestId);
                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(requestXml);
                dispatcherMessage.ContentType = "text/xml";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }        

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var issueGiftCardResult = XmlHelper.CreateInstanceFromXml<IssueGiftCardResult>(dispatcherMessage.EndPointResponse, true);

                string result;
                if (issueGiftCardResult.IsSuccess)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    result = SetSuccessResult(message.FaMessage, message.RsCode, issueGiftCardResult);
                }
                else
                {
                    var message = await requestManager.GetResultMessageByTitle(issueGiftCardResult.Result);
                    result = SetUnSuccessResult(issueGiftCardResult.Message, message.RsCode);
                }
                dispatcherMessage.EndPointResponse = result;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private bool IsBadRequest(RequestModel requestItem)
        {
            return requestItem.Terminal != "KioskCard";
        }

        private string SetUnSuccessResult(string message, int rsCode)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = message

            }.ToJson();
        }

        private string SetSuccessResult(string message, int rsCode, IssueGiftCardResult issueGiftCardResult)
        {
            return new
            {
                IsSuccess = true,
                RsCode = rsCode,
                Message = message,
                ResultData = new
                {
                    AmountCommissionPerCard = issueGiftCardResult.ResultData,
                    GiftCards = issueGiftCardResult.ObjArray.AnyType.Select(giftcard => new
                    {
                        giftcard.CardPAN,
                        giftcard.Pin1,
                        giftcard.Track1,
                        giftcard.Track2,
                        giftcard.Track3,
                        giftcard.Cvv2,
                        giftcard.ExpDate,
                        PrintOnCardDataObjects = giftcard.PrintOnCardDataList.PrintOnCardDataObj.Select(a => new
                        {
                            a.Data,
                            a.PosX,
                            a.PosY,
                            a.FontName,
                            a.FontSize,
                            a.FontStyle,
                            a.Alignment
                        })
                    })
                }
            }.ToJson();
        }
    }
}

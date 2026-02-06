using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Polly;
using System;
using System.Globalization;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.CIF.GetCardInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var mediatorOptions = dispatcherMessage.ApiOptions;
            var username = mediatorOptions["CMSHttpUsername"];
            var password = mediatorOptions["CMSHttpPassword"];
            var cmsUrl = mediatorOptions["CmsUrl"];
            try
            {
                var stream = new MemoryStream(dispatcherMessage.BodyBytes);
                var element = XElement.Load(stream);
                var cardPan = element.Descendants().Single(n => n.Name == "arg1").Value;

                if (string.IsNullOrWhiteSpace(cardPan) || cardPan.Length != 16 || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                    throw new MediatorException("Invalid Data", 1038);
                dispatcherMessage.SetExtraValue("cardNumber", cardPan);
                dispatcherMessage.EndPointModel.EndPointUri = cmsUrl;
                dispatcherMessage.EndPointModel.QueryStrings.Add("serviceName", "getCardInformation");
                dispatcherMessage.EndPointModel.QueryStrings.Add("userName", username);
                dispatcherMessage.EndPointModel.QueryStrings.Add("password", password);
                dispatcherMessage.EndPointModel.QueryStrings.Add("cardPAN", cardPan);
                dispatcherMessage.EndPointModel.MethodName = "";
                dispatcherMessage.ContentType = "text/xml";
            }
            catch (MediatorException mex)
            {
                logger.LogWarning(mex, mex.Message);
                var message = await requestManager.GetResultMessageByRsCode(mex.RsCode);
                var result = new CardInfoVO
                {
                    Message = message.FaMessage,
                    RsCode = "UNSUCCESSFUL"
                };
                dispatcherMessage.EndPointResponse = GetBadResponseString(result);
            }
            catch (Exception ex)
            {
                var message = await requestManager.GetResultMessageByRsCode(0);

                logger.MediatorInFlowCatch("Mediator.CIF.GetCardInfo failed.", ex);
                var result = new CardInfoVO
                {
                    Message = message.FaMessage,
                    RsCode = "UNSUCCESSFUL"
                };
                dispatcherMessage.EndPointResponse = GetBadResponseString(result);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var endPointResponse = dispatcherMessage.EndPointResponse;
                dynamic serializedResult = null;

                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async cancellationToken => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<CardInfoVO>());

                var resultMessage = string.Empty;
                switch (serializedResult)
                {
                    case CardInfoVO result:
                        if (result.RsCode == "Success")
                        {
                            var coreRes = new CoreDepositResult
                            {
                                AccountType = "KOOTAH_MODDAT_ABER_BANK",
                                IBan = string.Empty
                            };
                            resultMessage = CreateSepahResult(result, dispatcherMessage, coreRes);
                        }
                        else
                        {
                            resultMessage = GetBadResponseString(new CardInfoVO
                            {
                                Message = result.Message,
                                RsCode = "UNSUCCESSFUL"
                            });
                        }
                        break;
                    case GeneralVO result:
                        var cardInfoVo = new CardInfoVO
                        {
                            Message = result.errorMessage,
                            RsCode = "UNSUCCESSFUL"
                        };
                        resultMessage = GetBadResponseString(cardInfoVo);
                        break;
                }

                dispatcherMessage.EndPointResponse = resultMessage;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("Mediator.CIF.GetCardInfo failed.", ex);
                var cardInfoVo = new CardInfoVO
                {
                    Message = (await requestManager.GetResultMessageByRsCode(0)).FaMessage,
                    RsCode = "UNSUCCESSFUL"
                };
                dispatcherMessage.EndPointResponse = GetBadResponseString(cardInfoVo);
            }
            dispatcherMessage.ContentType = "text/xml; charset=utf-8";
        }

        private string CreateSepahResult(CardInfoVO cardInfoVo, DispatcherMessage dispatcherMessage, CoreDepositResult coreDepositResult)
        {
            var cardProduct = GetCardProductValue(int.Parse(cardInfoVo.CardType));
            var cardNumber = dispatcherMessage.GetExtraValue<string>("cardNumber");
            var sepahResult = cardInfoVo.RsCode != "Success" ?
                GetBadResponseString(new Message { FaMessage = cardInfoVo.Message, EnMessage = "UNSUCCESSFUL" }) :
                $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                           <S:Header>
                              <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAIeABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMjA1LjYyOAAjd2VibG9naWMuYXBwLkNhcmRNYW5hZ2VyQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk5MDEyNy40MDMAG3dlYmxvZ2ljLmFwcC5DSUZBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODEzLjU4OQAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTgxMDAzLjgxABx3ZWJsb2dpYy5hcHAuQkNNU0FwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5NjEwMTYuMjM4ACN3ZWJsb2dpYy5hcHAuTWVyY2hhbnRXZWJTZXJ2aWNlX2VhcgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADlYxMzk4MTAxOC4zMDAwAAA=</WorkContext>
                           </S:Header>
                           <S:Body>
                              <ns0:getCardInfoResponse xmlns:ns0=""http://ws.sepah.com/"">
                                 <return>
                                    <accountList>
                                       <accNum>{cardInfoVo.MainAccountNumber?.Replace(".", "")}</accNum>
                                       <accountType>{coreDepositResult.AccountType}</accountType>
                                       <iban>{coreDepositResult.IBan}</iban>
                                    </accountList>
                                    <cardNumber>{cardNumber}</cardNumber>
                                    <cardProduct>{cardProduct}</cardProduct>
                                    <cardProductName>{cardInfoVo.CardGroupName}</cardProductName>
                                    <cardStatus>{CardStatusCmsToSepah(cardInfoVo?.CardState)}</cardStatus>
                                    <firstName>{cardInfoVo.CustomerFullName}</firstName>
                                    <lastName>{cardInfoVo.CustomerFullName}</lastName>
                                    <latinFirstName></latinFirstName>
                                    <latinLastName></latinLastName>
                                    <nationalCode>{cardInfoVo.Nin.ToSafeNullEmpty("0")}</nationalCode>
                                    <requesterBranchCode>{cardInfoVo.BranchCode}</requesterBranchCode>
                                </return>
                              </ns0:getCardInfoResponse>
                           </S:Body>
                        </S:Envelope>";
             return sepahResult;
            //<cardProductName>{CardTypeCmsToSepah(cardInfoVo?.CardType)}</cardProductName>
        }

        private static string GetBadResponseString(Message message)
        {
            var datetime = DateTime.Now;
            var pc = new PersianCalendar();
            var exceptionDate = $"{pc.GetYear(datetime)}{pc.GetMonth(datetime).ToString().PadLeft(2, '0')}{pc.GetDayOfMonth(datetime).ToString().PadLeft(2, '0')}";
            var exceptionTime = $"{pc.GetHour(datetime).ToString().PadLeft(2, '0')}{pc.GetMinute(datetime).ToString().PadLeft(2, '0')}{pc.GetSecond(datetime).ToString().PadLeft(2, '0')}";
            var res = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                           <S:Header>
                              <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAImACF3ZWJsb2dpYy5hcHAuU3RhdGVtZW50QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk3MDQyNy4xNTcAGndlYmxvZ2ljLmFwcC5BU0FwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjUuNjIwACZ3ZWJsb2dpYy5hcHAuQWNjb3VudE1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODI5Ljk4MwAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzYAI3dlYmxvZ2ljLmFwcC5NZXJjaGFudFdlYlNlcnZpY2VfZWFyAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAOVjEzOTcxMDA1LjEwMDAAAA==</WorkContext>
                           </S:Header>
                           <S:Body>
                              <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                 <faultcode>ns0:Server</faultcode>
                                 <faultstring>general.exceptions.GlobalException</faultstring>
                                 <detail>
                                    <ns0:GlobalException xmlns:ns0=""http://ws.sepah.com/"">
                                       <description>{message.FaMessage}</description>
                                       <errorCode>{message.EnMessage}</errorCode>
                                       <exceptionDate>{exceptionDate}</exceptionDate>
                                       <exceptionTime>{exceptionTime}</exceptionTime>
                                       <exceptionType/>
                                       <refId/>
                                    </ns0:GlobalException>
                                 </detail>
                              </ns0:Fault>
                           </S:Body>
                        </S:Envelope>";
            return res;
        }

        public string GetCardProductValue(int index)
        {
            return Enum.IsDefined(typeof(CardProduct), index) ? ((CardProduct)index).ToString() : "CASH_CARD";
        }

        private static string CardStatusCmsToSepah(string cMsCardStatusEnumStr)
        {
            var result = string.Empty;
            var cMsCardStatusEnum = (CMSCardStatusEnum)Enum.Parse(typeof(CMSCardStatusEnum), cMsCardStatusEnumStr);
            switch (cMsCardStatusEnum)
            {
                case CMSCardStatusEnum.Enabled:
                    result = Enum.GetName(typeof(SepahCardStatusEnum), SepahCardStatusEnum.COLD);
                    break;
                case CMSCardStatusEnum.Disabled:
                    result = Enum.GetName(typeof(SepahCardStatusEnum), SepahCardStatusEnum.INACTIVE);
                    break;
                case CMSCardStatusEnum.Hot:
                    result = Enum.GetName(typeof(SepahCardStatusEnum), SepahCardStatusEnum.HOT);
                    break;
                case CMSCardStatusEnum.Expired:
                    break;
                default:
                    break;
            }
            return result;
        }

        private static string CardTypeCmsToSepah(string cMsCardTypeEnumStr)
        {
            var result = string.Empty;
            var cMsCardTypeEnum = (CMSCardTypeEnum)Enum.Parse(typeof(CMSCardTypeEnum), cMsCardTypeEnumStr);
            switch (cMsCardTypeEnum)
            {
                case CMSCardTypeEnum.DebitCard:
                    result = Enum.GetName(typeof(SepahCardProductEnum), SepahCardProductEnum.CASH_CARD);
                    break;
                case CMSCardTypeEnum.CreditCard:
                    result = Enum.GetName(typeof(SepahCardProductEnum), SepahCardProductEnum.CREDIT_CARD);
                    break;
                case CMSCardTypeEnum.GiftCard:
                    result = Enum.GetName(typeof(SepahCardProductEnum), SepahCardProductEnum.GIFT_CARD);
                    break;
                case CMSCardTypeEnum.BonCard:
                    result = Enum.GetName(typeof(SepahCardProductEnum), SepahCardProductEnum.BON_CRAD);
                    break;
                case CMSCardTypeEnum.CyberCard:
                    break;
                case CMSCardTypeEnum.LoanCard:
                    break;
                default:
                    break;
            }
            return result;
        }

        public string GetAccountTypeValue(int index)
        {
            return Enum.IsDefined(typeof(AccountType), index) ? ((AccountType)index).ToString() : "OTHER";
        }

        private static string GetBadResponseString(CardInfoVO cardInfoVo)
        {
            var datetime = DateTime.Now;
            var pc = new PersianCalendar();
            var exceptionDate = $"{pc.GetYear(datetime)}{pc.GetMonth(datetime).ToString().PadLeft(2, '0')}{pc.GetDayOfMonth(datetime).ToString().PadLeft(2, '0')}";
            var exceptionTime = $"{pc.GetHour(datetime).ToString().PadLeft(2, '0')}{pc.GetMinute(datetime).ToString().PadLeft(2, '0')}{pc.GetSecond(datetime).ToString().PadLeft(2, '0')}";
            var res = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
               <S:Header>
                  <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAImACF3ZWJsb2dpYy5hcHAuU3RhdGVtZW50QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk3MDQyNy4xNTcAGndlYmxvZ2ljLmFwcC5BU0FwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjUuNjIwACZ3ZWJsb2dpYy5hcHAuQWNjb3VudE1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODI5Ljk4MwAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzYAI3dlYmxvZ2ljLmFwcC5NZXJjaGFudFdlYlNlcnZpY2VfZWFyAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAOVjEzOTcxMDA1LjEwMDAAAA==</WorkContext>
               </S:Header>
               <S:Body>
                 <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <faultcode>ns0:Server</faultcode>
                       <faultstring>general.exceptions.GlobalException</faultstring>
                       <detail>
                          <ns0:GlobalException xmlns:ns0=""http://ws.sepah.com/"">
                             <description>{cardInfoVo.Message}</description>
                             <errorCode>{cardInfoVo.RsCode}</errorCode>
                             <exceptionDate>{exceptionDate}</exceptionDate>
                             <exceptionTime>{exceptionTime}</exceptionTime>
                             <exceptionType/>
                             <refId/>
                          </ns0:GlobalException>
                       </detail>
                    </ns0:Fault>
                 </S:Body>
              </S:Envelope>";
            return res;
        }

     }


}

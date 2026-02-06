using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Linq;

namespace Mediator.BranchGateWebService.CardManagerWebService.getShetabCardInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
                var isValid = await cacheService.ValidateSepahTransactionId(
                        dispatcherMessage.ClientId + ":" + xmlElement.GetXmlPropValue("rrn"));

                if (!isValid)
                    throw new MediatorException("کد مرجع تراکنش صحیح نمی باشد", 0);

                if (xmlElement.GetXmlPropValue("sequence").Length > 8)
                    throw new MediatorException("شماره ترتیب درگاه صحیح نمی باشد", 0);

                var clientIp = xmlElement.GetXmlPropValue("clientIP");
                if (string.IsNullOrWhiteSpace(clientIp))
                    throw new MediatorException("clientIp ارسال نشده است", 0);

                var clientPhoneNumber = xmlElement.GetXmlPropValue("clientPhoneNumber");
                if (string.IsNullOrWhiteSpace(clientPhoneNumber) || clientPhoneNumber.Length < 10 || !clientPhoneNumber.Substring(clientPhoneNumber.Length - 10).All(char.IsDigit))
                {
                    dispatcherMessage.EndPointResponse = GetBadResponseString("فرمت شماره تلفن همراه نادرست است", "INVALID_PARAMETER_MOBILE_NUMBER");
                    return;
                }
                var mediatorOptions = dispatcherMessage.ApiOptions;

                if (Convert.ToBoolean(mediatorOptions["CheckOwnerMobileNumberInCardInformation"]))
                {
                    var mobileNumber = dispatcherMessage.GetExtraValue<string>("MobileNumber");

                    if (string.IsNullOrWhiteSpace(mobileNumber) || mobileNumber.Length < 10)
                    {
                        dispatcherMessage.EndPointResponse = GetBadResponseString("تراکنش تنها با کارت بانکی متعلق به صاحب سیم کارت ممکن است", "NOT_EXIST_MOBILE_NUMBER");
                        return;
                    }

                    if (clientPhoneNumber.Substring(clientPhoneNumber.Length - 10) != mobileNumber.Substring(mobileNumber.Length - 10))
                    {
                        dispatcherMessage.EndPointResponse = GetBadResponseString("تراکنش تنها با کارت بانکی متعلق به صاحب سیم کارت ممکن است", "NOT_EXIST_MOBILE_NUMBER");
                        return;
                    }
                }

                var requestJson = new
                {
                    MerchantCode = "0",
                    TerminalCode = "0",
                    SourceCardnumber = xmlElement.GetXmlPropValue("sourceCardNumber"),
                    DestinationCardNumber = xmlElement.GetXmlPropValue("destinationCardNumber"),
                    Pin2 = "123456",
                    Cvv2 = "1234",
                    Terminal = "Internet",
                    AppName = "",
                    ClientEmail = "",
                    ClientIP = clientIp,
                    ClientUserAgent = "",
                    ClientDeviceId = "",
                    ClientPlatform = "",
                    ClientMobileNumber = clientPhoneNumber,
                    TransactionId = xmlElement.GetXmlPropValue("rrn"),
                    ExpireMonth = "12",
                    ExpireYear = "99"
                }.ToJson();

                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(requestJson);
                dispatcherMessage.EndPointModel.EndPointUri =
                    dispatcherMessage.EndPointModel.EndPointUri.Trim('/') + "/Api/v1/PaymentServices/GetCardInfo";
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex,ex.Message);
                dispatcherMessage.EndPointResponse = dispatcherMessage.EndPointResponse = GetBadResponseString(ex.Message, "CARD_INVALID_REQUEST");
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                dispatcherMessage.EndPointResponse = dispatcherMessage.EndPointResponse = GetBadResponseString(message.FaMessage, "CARD_INVALID_REQUEST");
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string errorCode = "";
            try
            {
                var responseItem = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseType>();
                errorCode = MapRsCodeToErrorCode(responseItem.RsCode);

                if (!responseItem.IsSuccess)
                    throw new MediatorException(responseItem.Message, responseItem.RsCode);

                var res = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                           <S:Header>
                              <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHWABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNDMxLjM3MAAad2VibG9naWMuYXBwLlBHQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0ABVzaC43X3YyLjExLjVfOTgwODA4XzEAI3dlYmxvZ2ljLmFwcC5DYXJkTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5NzAzMDguMzA2ACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODA4LjMxMAAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTUwNzI1LjYzAAA=</WorkContext>
                           </S:Header>
                           <S:Body>
                              <ns0:getShetabCardInfoResponse xmlns:ns0=""http://ws/"">
                                 <return>
                                    <additionalReceiptInfo/>
                                    <controllingData>00000000</controllingData>
                                    <defaultAccount/>
                                    <firstName>{responseItem.ResultData}</firstName>
                                    <lastName></lastName>
                                 </return>
                              </ns0:getShetabCardInfoResponse>
                           </S:Body>
                        </S:Envelope>";

                dispatcherMessage.EndPointResponse = res;

            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex, ex.Message);
                dispatcherMessage.EndPointResponse = GetBadResponseString(ex.Message, errorCode);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("BranchGateWebService.CardManagerWebService.getShetabCardInfo failed.", ex);
                dispatcherMessage.EndPointResponse = GetBadResponseString(ex.Message, errorCode);
            }
            dispatcherMessage.ContentType = "text/xml; charset=utf-8";
        }

        private string MapRsCodeToErrorCode(int rsCode)
        {
            string errorCode;
            switch (rsCode)
            {
                case 0:
                    errorCode = "UNKNOWN_ERROR";
                    break;
                case 29:
                    errorCode = "CARD_UNKNOWN_CARD_NUMBER";
                    break;
                case 37:
                    errorCode = "CARD_INACTIVE_JOINT_CARD_ACCOUNT";
                    break;
                case 30:
                    errorCode = "CARD_INVALID_CARD_INFO";
                    break;
                case 38:
                    errorCode = "CARD_EXPIRED";
                    break;
                case 19:
                    errorCode = "CARD_IS_INACTIVE";
                    break;
                case 11:
                    errorCode = "CARD_INVALID_REQUEST";
                    break;
                case 10:
                    errorCode = "INVALID_PASSWORD";
                    break;
                case 48:
                    errorCode = "LIMITATION_AMOUNT_MAX_DAILY_WITHDRAW_PIN2";
                    break;
                case 26:
                    errorCode = "BALANCE_NOT_ENOUGH";
                    break;
                case 16:
                    errorCode = "LIMITATION_INVALID_PASSWORD_COUNT";
                    break;
                default:
                    errorCode = "CARD_INVALID_REQUEST";
                    break;
            }
            return errorCode;
        }

        private static string GetBadResponseString(string message, string errorCode)
        {
            var res = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Header>
                          <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHWABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNDMxLjM3MAAad2VibG9naWMuYXBwLlBHQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0ABVzaC43X3YyLjExLjVfOTgwODA4XzEAI3dlYmxvZ2ljLmFwcC5DYXJkTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTguMzA2ACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODA4LjMxMAAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTUwNzI1LjYzAAA=</WorkContext>
                       </S:Header>
                       <S:Body>
                          <ns0:getShetabCardInfoResponse xmlns:ns0=""http://ws/"">
                             <return>
                                <additionalReceiptInfo/>
                                <defaultAccount/>
                                <errorMessageList>
                                   <description>{message}</description>
                                   <errorCode>{errorCode}</errorCode>
                                </errorMessageList>
                             </return>
                          </ns0:getShetabCardInfoResponse>
                       </S:Body>
                    </S:Envelope>";

            return res;

            //$@"<?xml version=""1.0"" encoding=""UTF-8""?>
            //    <S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
            //    <S:Header>
            //        <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHPABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNDMxLjM3MAAad2VibG9naWMuYXBwLlBHQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AA52Mi4xMS41Xzk3MDEyOAAjd2VibG9naWMuYXBwLkNhcmRNYW5hZ2VyQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk3MTEwOS40MDMALHdlYmxvZ2ljLmFwcC5XZWJTZXJ2aWNlQnJhbmNoR2F0ZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA3MzAuMzA4ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzYAAA==</WorkContext>
            //    </S:Header>
            //        <S:Body>
            //            <ns0:getShetabCardInfoResponse xmlns:ns0=""http://ws/"">
            //            <return>
            //            <errorMessageList>
            //            <description>{message}</description>
            //            <errorCode>CARD_INVALID_REQUEST</errorCode>
            //            </errorMessageList>
            //            </return>
            //            </ns0:getShetabCardInfoResponse>
            //        </S:Body>
            //    </S:Envelope>";
        }
    }
}

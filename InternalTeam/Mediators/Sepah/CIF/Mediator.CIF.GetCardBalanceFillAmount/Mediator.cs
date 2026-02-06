using System;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.CIF.GetCardBalanceFillAmount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var corePassword = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                var coreHttpUrl = mediatorOptions["CoreHttpUsecaseRunnerUrl"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>                    
                                <list>
                                <usecases username=""{username}"" password=""{corePassword}"" currentBranch=""{currentBranch}"" ip=""{ip}"" basedir=""/resources/service_patterns"" addressmode=""relative"">
                                <usecase pattern=""view-deposit-amount.txt"" subsystem=""deposit"" name=""VIEW_DEPOSIT_AMOUNT"">
                                <request no=""1""/>
                                <request no=""2""/>
                                <request no=""3"">
                        	        <parameter type=""constant"" value=""{dispatcherMessage.GetExtraValue<string>("DepositeNumber")}"" key=""depositNumber""/>
                        	        <parameter type=""query"" value=""select c.swiftInfo.isoCode from Currency c where c.swiftInfo.swiftCode = 'IRR' "" key=""currencies""/>
                                </request>
                                </usecase>
                                </usecases>
                                </list>";

                dispatcherMessage.EndPointModel.EndPointUri = coreHttpUrl;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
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
                dispatcherMessage.EndPointResponse = GetBadResponseString(message);
                dispatcherMessage.ContentType = "application/xml";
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
                  .FallbackAsync(async (cancellationToken) => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<ResponseModel>());

                switch (serializedResult)
                {
                    case ResponseModel model:
                        {
                            var rsCode = model.TransferMoneyReturnVO.RsCode;
                            var message = await requestManager.GetThirdPartyResultMessages("Core", rsCode);

                            if (message.RsCode == 1)
                            {
                                var coreRes = new CoreDepositResult
                                {
                                    IsSuccess = true,
                                    Message = message.FaMessage,
                                    RsCode = message.RsCode,
                                    CurrentAmount = model.TransferMoneyReturnVO.CurrentAmount,
                                    CurrentWithdrawableAmount = model.TransferMoneyReturnVO.CurrentWithdrawableAmount,
                                    IBan = string.Empty
                                };

                                var oldAccountTypeNumber =
                                    model.TransferMoneyReturnVO.OtherValues.GetValue("oldAccountTypeNumber");
                                int.TryParse(oldAccountTypeNumber, out var accountTypeIndex);
                                coreRes.AccountType = GetAccountTypeValue(accountTypeIndex);

                                var cardInfoRes = dispatcherMessage.GetExtraValue<string>("GetCardBalanceResponse").JsonDeserialize<CardInfoVO>();
                                dispatcherMessage.EndPointResponse = CreateSepahResult(cardInfoRes, dispatcherMessage, coreRes);
                            }
                            else
                            {
                                message = await requestManager.GetResultMessageByRsCode(1187);
                                message.EnMessage = "UNSUCCESSFUL";
                                message.FaMessage = model.TransferMoneyReturnVO.ErrorMessage;
                                dispatcherMessage.EndPointResponse = GetBadResponseString(message);
                                dispatcherMessage.FlowState = false;
                            }
                            break;
                        }
                    case GeneralVO model:
                        {
                            var message = await requestManager.GetResultMessageByRsCode(1187);
                            message.FaMessage = model.errorMessage;
                            message.EnMessage = "UNSUCCESSFUL";
                            dispatcherMessage.EndPointResponse = GetBadResponseString(message);
                            dispatcherMessage.FlowState = false;
                            break;
                        }
                }
            }
            catch (MediatorException mex)
            {
                throw mex;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("UnhanledOutFlowException", ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                message.EnMessage = "UNSUCCESSFUL";
                dispatcherMessage.EndPointResponse = GetBadResponseString(message);
                dispatcherMessage.FlowState = false;
            }
        }
    
        //var stream = new MemoryStream(Encoding.UTF8.GetBytes(dispatcherMessage.EndPointResponse));
        //var element = XElement.Load(stream);
        ////var rsCode = element.Descendants().Last(n => n.Name == "rsCode").Value;
        //var currentAmount = element.Descendants().Single(n => n.Name == "currentAmount").Value;
        //var currentWithdrawableAmount = element.Descendants().Single(n => n.Name == "currentWithdrawableAmount").Value;

        //if (rsCode.ToLower() == "de_01")
        //{
        //    var message = await requestManager.GetResultMessageByRsCode(1);
        //    var coreRes = new CoreDepositResult
        //    {
        //        IsSuccess = true,
        //        Message = message.FaMessage,
        //        RsCode = message.RsCode,
        //        CurrentAmount = currentAmount,
        //        CurrentWithdrawableAmount = currentWithdrawableAmount,
        //        IBan = string.Empty
        //    };
        //    var cardInfoRes = dispatcherMessage.GetExtraValue<string>("GetCardBalanceResponse").JsonDeserialize<CardInfoVO>();
        //    dispatcherMessage.EndPointResponse = CreateSepahResult(cardInfoRes, dispatcherMessage, coreRes);
        //}
        //else
        //{
        //    var message = await requestManager.GetResultMessageByRsCode(1187);
        //    message.EnMessage = "UNSUCCESSFUL";
        //    dispatcherMessage.EndPointResponse = GetBadResponseString(message);
        //    dispatcherMessage.FlowState = false;
        //}

 
    private string CreateSepahResult(CardInfoVO cardInfoVo, DispatcherMessage dispatcherMessage, CoreDepositResult coreDepositResult)
    {
        var cardProduct = GetCardProductValue(int.Parse(cardInfoVo.CardType));
        var ccv2 = dispatcherMessage.GetExtraValue<string>("cardCvv2").ToZeroDefault();
        var customerId = "0";
        var expirationDate = cardInfoVo.ExpireDate.ToSafeSepahDate().ToZeroDefault();
        var delivererBranchCode = "0";
        var requesterBranchCode = "0";
        var sequence = "0";
        var customerType = GetCutomerTypeValue(0);
        var cardNumber = dispatcherMessage.GetExtraValue<string>("cardNumber");
        var sepahResult = cardInfoVo.RsCode != "Success" ?
            GetBadResponseString(new Message { FaMessage = cardInfoVo.Message, EnMessage = "UNSUCCESSFUL" }) :
            $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                           <S:Header>
                              <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAJ2ABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAI3dlYmxvZ2ljLmFwcC5DYXJkTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA5MTAuNDAwABt3ZWJsb2dpYy5hcHAuQ0lGQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDgxMy41ODkAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NwAcd2VibG9naWMuYXBwLkJDTVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTYxMDE2LjIzOAAjd2VibG9naWMuYXBwLk1lcmNoYW50V2ViU2VydmljZV9lYXIAAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AA5WMTM5NzEwMDUuMTAwMAAA</WorkContext>
                           </S:Header>
                           <S:Body>
                              <ns0:getCardBalanceResponse xmlns:ns0=""http://ws.sepah.com/"">
                                 <return>
                                    <accountList>
                                       <accNum>{cardInfoVo.MainAccountNumber?.Replace(".", "")}</accNum>
                                       <accountType>{coreDepositResult.AccountType}</accountType>
                                       <actualAmount>{coreDepositResult.CurrentAmount}</actualAmount>
                                       <availableAmount>{coreDepositResult.CurrentWithdrawableAmount}</availableAmount>
                                       <iban>{coreDepositResult.IBan}</iban>
                                    </accountList>
                                    <cardNumber>{cardNumber}</cardNumber>
                                    <cvv2>{ccv2}</cvv2>
                                    <customerId>{customerId}</customerId>
                                    <customerType>{customerType}</customerType>
                                    <expirationDate>{expirationDate}</expirationDate>
                                    <delivererBranchCode>{delivererBranchCode}</delivererBranchCode>
                                    <sequence>{sequence}</sequence>
                                    <track1></track1>
                                    <track2></track2>
                                    <cardProduct>{cardProduct}</cardProduct>
                                    <cardProductName>{CardTypeCmsToSepah(cardInfoVo?.CardType)}</cardProductName>
                                    <cardStatus>{CardStatusCmsToSepah(cardInfoVo?.CardState)}</cardStatus>
                                    <firstName>{cardInfoVo.CustomerFullName}</firstName>
                                    <lastName>{cardInfoVo.CustomerFullName}</lastName>
                                    <latinFirstName>{cardInfoVo.CustomerFullName}</latinFirstName>
                                    <latinLastName>{cardInfoVo.CustomerFullName}</latinLastName>
                                    <nationalCode>{cardInfoVo.Nin.ToSafeNullEmpty("0")}</nationalCode>
                                    <requesterBranchCode>{requesterBranchCode}</requesterBranchCode>
                                 </return>
                              </ns0:getCardBalanceResponse>
                           </S:Body>
                        </S:Envelope>";
        return sepahResult;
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

    public string GetCutomerTypeValue(int index)
    {
        return Enum.IsDefined(typeof(CustomerType), index) ? ((CustomerType)index).ToString() : "NULL";
    }
    public string GetCardProductValue(int index)
    {
        return Enum.IsDefined(typeof(CardProduct), index) ? ((CardProduct)index).ToString() : "CASH_CARD";
    }
}
}

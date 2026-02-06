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
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Serialization;
using ServiceBus.ApiGateway.Core.Business.Cms;

namespace Mediator.CMSCif.GetCardBalance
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

                var bodyBytes = dispatcherMessage.BodyBytes;
                var stream = new MemoryStream(bodyBytes);
                var element = XElement.Load(stream);
                var cardPan = element.Descendants().Single(n => n.Name == "arg1").Value;

                if (string.IsNullOrWhiteSpace(cardPan) || cardPan.Length != 16 || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                    throw new MediatorException("Invalid Data", 1038);

                var customertCardsString = dispatcherMessage.GetExtraValue<string>("MEDIATOR.CIF.GETCUSTOMERCARDLIST");
                var customerCards = customertCardsString.JsonDeserializeUnsafe<List<CardVO>>();

                if (customerCards.All(a => a.CardPAN != cardPan))
                    throw new MediatorException("Invalid Data", 1677);

                
                dispatcherMessage.SetExtraValue("cardNumber", cardPan);
                dispatcherMessage.SetExtraValue("cardCvv2", customerCards.FirstOrDefault(c=>c.CardPAN== cardPan)?.Cvv2);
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
                logger.LogWarning(mex,"Mediator.CMSCif.GetCardBalance failed.");
                var meesage = await requestManager.GetResultMessageByRsCode(mex.RsCode);
                var result = new CardInfoVO
                {
                    Message = meesage.FaMessage,
                    RsCode = "UNSUCCESSFUL"
                };
                dispatcherMessage.EndPointResponse = GetBadResponseString(result);
            }
            catch (Exception ex)
            {
                var meesage = await requestManager.GetResultMessageByRsCode(0);

                logger.MediatorInFlowCatch("Mediator.CMSCif.GetCardBalance failed.", ex);
                var result = new CardInfoVO
                {
                    Message = meesage.FaMessage,
                    RsCode = "UNSUCCESSFUL"
                };
                dispatcherMessage.EndPointResponse = GetBadResponseString(result);
            }
        }
        [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CardVO")]
        public class CardVO
        {
            [XmlElement(ElementName = "cardPAN")]
            public string CardPAN { get; set; }
            [XmlElement(ElementName = "state")]
            public string State { get; set; }
            [XmlElement(ElementName = "cvv2")]
            public string Cvv2 { get; set; }
            [XmlElement(ElementName = "expireDate")]
            public string ExpireDate { get; set; }
            [XmlElement(ElementName = "mainDepositNumber")]
            public string MainDepositNumber { get; set; }
            [XmlElement(ElementName = "accountType")]
            public string AccountType { get; set; }
            [XmlElement(ElementName = "hasPin3")]
            public string HasPin3 { get; set; }
            [XmlElement(ElementName = "pin2State")]
            public string Pin2State { get; set; }
            [XmlElement(ElementName = "pin1ValidationType")]
            public string Pin1ValidationType { get; set; }
            [XmlElement(ElementName = "pin2ValidationType")]
            public string Pin2ValidationType { get; set; }
            [XmlElement(ElementName = "supportQRCode")]
            public string SupportQRCode { get; set; }
            [XmlElement(ElementName = "readyToDeliver")]
            public string ReadyToDeliver { get; set; }
            [XmlElement(ElementName = "hotCardRequestSrc")]
            public string HotCardRequestSrc { get; set; }
            [XmlElement(ElementName = "subsidiaryAccountNumbers")]
            public SubsidiaryAccountNumbers SubsidiaryAccountNumbers { get; set; }
        }

        [XmlRoot(ElementName = "subsidiaryAccountNumbers")]
        public class SubsidiaryAccountNumbers
        {
            [XmlElement(ElementName = "string")]
            public string String { get; set; }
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
                            dispatcherMessage.SetExtraValue("GetCardBalanceResponse", result.ToJson());
                            dispatcherMessage.SetExtraValue("DepositeNumber", result.MainAccountNumber);
                        }
                        else
                        {
                            resultMessage = GetBadResponseString(new CardInfoVO
                            {
                                Message = result.Message,
                                RsCode = "UNSUCCESSFUL"
                            });
                            dispatcherMessage.FlowState = false;
                        }
                        break;
                    case GeneralVO result:
                        var cardInfoVo = new CardInfoVO
                        {
                            Message = result.errorMessage,
                            RsCode = "UNSUCCESSFUL"
                        };
                        resultMessage = GetBadResponseString(cardInfoVo);
                        dispatcherMessage.FlowState = false;

                        break;
                }

                dispatcherMessage.EndPointResponse = resultMessage;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("Mediator.CMSCif.GetCardBalance failed.", ex);
                dispatcherMessage.FlowState = false;
                var cardInfoVo = new CardInfoVO
                {
                    Message = (await requestManager.GetResultMessageByRsCode(0)).FaMessage,
                    RsCode = "UNSUCCESSFUL"
                };
                dispatcherMessage.EndPointResponse = GetBadResponseString(cardInfoVo);
            }
            dispatcherMessage.ContentType = "text/xml; charset=utf-8";
        }

        //private string CreateSepahResult(CardInfoVO cardInfoVo, DispatcherMessage dispatcherMessage, CoreDepositResult coreDepositResult)
        //{
        //    int.TryParse(cardInfoVo.AccountType, out var index);
        //    var accountType = GetAccountTypeValue(index);
        //    var cardProduct = GetCardProductValue(0);
        //    var ccv2 = "0";
        //    var customerId = "0";
        //    var expirationDate = "0";
        //    var delivererBranchCode = "0";
        //    var requesterBranchCode = "0";
        //    var sequence = "0";
        //    var customerType = GetCutomerTypeValue(0);
        //    var cardNumber = dispatcherMessage.GetExtraValue<string>("cardNumber");
        //    var sepahResult = cardInfoVo.RsCode != "Success" ?
        //        GetBadResponseString(cardInfoVo) :
        //        $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
        //                   <S:Header>
        //                      <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAJ2ABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAI3dlYmxvZ2ljLmFwcC5DYXJkTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA5MTAuNDAwABt3ZWJsb2dpYy5hcHAuQ0lGQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDgxMy41ODkAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NwAcd2VibG9naWMuYXBwLkJDTVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTYxMDE2LjIzOAAjd2VibG9naWMuYXBwLk1lcmNoYW50V2ViU2VydmljZV9lYXIAAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AA5WMTM5NzEwMDUuMTAwMAAA</WorkContext>
        //                   </S:Header>
        //                   <S:Body>
        //                      <ns0:getCardBalanceResponse xmlns:ns0=""http://ws.sepah.com/"">
        //                         <return>
        //                            <accountList>
        //                               <accNum>{cardInfoVo?.MainAccountNumber?.Replace(".", "")}</accNum>
        //                               <accountType>{accountType}</accountType>
        //                               <actualAmount>{coreDepositResult?.CurrentAmount}</actualAmount>
        //                               <availableAmount>{coreDepositResult?.CurrentWithdrawableAmount}</availableAmount>
        //                               <iban>{coreDepositResult?.IBan}</iban>
        //                            </accountList>
        //                            <cardNumber>{cardNumber}</cardNumber>
        //                            <cvv2>{ccv2}</cvv2>
        //                            <customerId>{customerId}</customerId>
        //                            <customerType>{customerType}</customerType>
        //                            <expirationDate>{expirationDate}</expirationDate>
        //                            <delivererBranchCode>{delivererBranchCode}</delivererBranchCode>
        //                            <sequence>{sequence}</sequence>
        //                            <track1></track1>
        //                            <track2></track2>
        //                            <cardProduct>{cardProduct}</cardProduct>
        //                            <cardProductName>{CardTypeCmsToSepah(cardInfoVo?.CardType)}</cardProductName>
        //                            <cardStatus>{CardStatusCmsToSepah(cardInfoVo?.CardState)}</cardStatus>
        //                            <firstName>{cardInfoVo?.CustomerFullName}</firstName>
        //                            <lastName>{cardInfoVo?.CustomerFullName}</lastName>
        //                            <latinFirstName>{cardInfoVo?.CustomerFullName}</latinFirstName>
        //                            <latinLastName>{cardInfoVo?.CustomerFullName}</latinLastName>
        //                            <nationalCode>{cardInfoVo?.Nin.ToSafeNullEmpty("0")}</nationalCode>
        //                            <requesterBranchCode>{requesterBranchCode}</requesterBranchCode>
        //                         </return>
        //                      </ns0:getCardBalanceResponse>
        //                   </S:Body>
        //                </S:Envelope>";
        //    return sepahResult;
        //}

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

        //private static string CardStatusCmsToSepah(string cMsCardStatusEnumStr)
        //{
        //    var result = string.Empty;
        //    var cMsCardStatusEnum = (CMSCardStatusEnum)Enum.Parse(typeof(CMSCardStatusEnum), cMsCardStatusEnumStr);
        //    switch (cMsCardStatusEnum)
        //    {
        //        case CMSCardStatusEnum.Enabled:
        //            result = Enum.GetName(typeof(SepahCardStatusEnum), SepahCardStatusEnum.COLD);
        //            break;
        //        case CMSCardStatusEnum.Disabled:
        //            result = Enum.GetName(typeof(SepahCardStatusEnum), SepahCardStatusEnum.INACTIVE);
        //            break;
        //        case CMSCardStatusEnum.Hot:
        //            result = Enum.GetName(typeof(SepahCardStatusEnum), SepahCardStatusEnum.HOT);
        //            break;
        //        case CMSCardStatusEnum.Expired:
        //            break;
        //        default:
        //            break;
        //    }
        //    return result;
        //}

        //private static string CardTypeCmsToSepah(string cMsCardTypeEnumStr)
        //{
        //    var result = string.Empty;
        //    var cMsCardTypeEnum = (CMSCardTypeEnum)Enum.Parse(typeof(CMSCardTypeEnum), cMsCardTypeEnumStr);
        //    switch (cMsCardTypeEnum)
        //    {
        //        case CMSCardTypeEnum.DebitCard:
        //            result = Enum.GetName(typeof(SepahCardProductEnum), SepahCardProductEnum.CASH_CARD);
        //            break;
        //        case CMSCardTypeEnum.CreditCard:
        //            result = Enum.GetName(typeof(SepahCardProductEnum), SepahCardProductEnum.CREDIT_CARD);
        //            break;
        //        case CMSCardTypeEnum.GiftCard:
        //            result = Enum.GetName(typeof(SepahCardProductEnum), SepahCardProductEnum.GIFT_CARD);
        //            break;
        //        case CMSCardTypeEnum.BonCard:
        //            result = Enum.GetName(typeof(SepahCardProductEnum), SepahCardProductEnum.BON_CRAD);
        //            break;
        //        case CMSCardTypeEnum.CyberCard:
        //            break;
        //        case CMSCardTypeEnum.LoanCard:
        //            break;
        //        default:
        //            break;
        //    }
        //    return result;
        //}

        //public string GetAccountTypeValue(int index)
        //{
        //    return Enum.IsDefined(typeof(AccountType), index) ? ((AccountType)index).ToString() : "OTHER";
        //}

        //public string GetCutomerTypeValue(int index)
        //{
        //    return Enum.IsDefined(typeof(CustomerType), index) ? ((CustomerType)index).ToString() : "NULL";
        //}
        //public string GetCardProductValue(int index)
        //{
        //    return Enum.IsDefined(typeof(CardProduct), index) ? ((CardProduct)index).ToString() : "CASH_CARD";
        //}
    }

    //public enum CardProduct
    //{
    //    CASH_CARD = 1,
    //    CREDIT_CARD = 2,
    //    GIFT_CARD = 3,
    //    BON_CRAD = 4
    //}


    //public enum CustomerType
    //{
    //    /// <remarks/>
    //    NULL,
    //    /// <remarks/>
    //    RealCustomer,
    //    /// <remarks/>
    //    LegalCustomer,
    //    /// <remarks/>
    //    ForeignLegalCustomer,
    //    /// <remarks/>
    //    ForeignRealCustomer,
    //}

    //public enum AccountType
    //{
    //    /// <remarks/>
    //    OTHER,
    //    /// <remarks/>
    //    JARI_TALAEI,
    //    /// <remarks/>
    //    KOOTAH_MODDAT_ABER_BANK,
    //    /// <remarks/>
    //    GHARZOLHASANEH_ABER_BANK,
    //    /// <remarks/>
    //    SAFAR_CART,
    //    /// <remarks/>
    //    SAFAR_CART_HAMKAR,
    //    /// <remarks/>
    //    SANDOOGH_MEHR_REZA,
    //    /// <remarks/>
    //    GHARZOLHASANEH_TALAEI,
    //    /// <remarks/>
    //    JARI_TALAEI_DOLATI,
    //    /// <remarks/>
    //    JARI_TALAEI_AFSARAN_AMEL,
    //    /// <remarks/>
    //    BON_CART_HAMKAR,
    //    /// <remarks/>
    //    BON_CART_ENERGY_ATOMI,
    //    /// <remarks/>
    //    BON_CART_IRAN_KHODRO,
    //    /// <remarks/>
    //    GHARZOLHASANEH_DANESHAMOOZI,
    //    /// <remarks/>
    //    KOOTAH_MODDAT_SARBAZAN_NIROO_ENTEZAMI,
    //    /// <remarks/>
    //    BON_CART_KHABARNEGARAN,
    //    /// <remarks/>
    //    CART_GARDESHGARI_KHAREJI,
    //    /// <remarks/>
    //    BON_CART_OMIDBAKHSHAN_HAYAT,
    //    /// <remarks/>
    //    CART_ETEBARI,
    //    /// <remarks/>
    //    BON_CART_TAAVONI_NEMOONEH_SABZ_SADRA,
    //    /// <remarks/>
    //    KOOTAH_MODDAT_IRAN_KHODRO,
    //    /// <remarks/>
    //    CART_HADIEYH,
    //    /// <remarks/>
    //    CART_HADIEYH_IARN_KHODRO,
    //    /// <remarks/>
    //    BON_CART_TABLIGHAT_RAVABET_OMOOMI,
    //    /// <remarks/>
    //    CART_EDALAT,
    //    /// <remarks/>
    //    BON_CART_EDAREH_KOL_MANABE_TABIEI_GHAZVIN,
    //    /// <remarks/>
    //    BON_CART_MOHEMMAT_SAZI,
    //    /// <remarks/>
    //    BON_CART_SHERKAT_KAVIR_TIER,
    //    /// <remarks/>
    //    JARI_ASHKHAS,
    //    /// <remarks/>
    //    JARI_DOLATI,
    //    /// <remarks/>
    //    JARI_NAMAYANDEGI,
    //    /// <remarks/>
    //    SEPORDEH_KOOTAH_MODDAT,
    //    /// <remarks/>
    //    GHARZOLHASANEH_AADI,
    //    /// <remarks/>
    //    GHARZOLHASANEH_DAR_GARDESH,
    //    /// <remarks/>
    //    GHARZOLHASANEH_JAVANAN,
    //    /// <remarks/>
    //    GHARZOLHASANEH_VIZHEH,
    //    /// <remarks/>
    //    GHARZOLHASANEH_MEHRE_REZA,
    //    /// <remarks/>
    //    HESABE_BANKHA_NAZD_MA,
    //    /// <remarks/>
    //    HASEB_JARI_RAKED,
    //    /// <remarks/>
    //    GHARZOLHASANEH_PASANDAZ_HOGHOOGHI,
    //    /// <remarks/>
    //    JARI_MOASSESAT_ETEBARI,
    //    /// <remarks/>
    //    GHARZOLHASANEH_VIZHEH_MASRAF_NASHODE,
    //    /// <remarks/>
    //    HASEB_JARI_ETEBARI,
    //    /// <remarks/>
    //    BON_KART_AYANDEH_ANDISH_NEGAR,
    //    /// <remarks/>
    //    BON_KART_SIMAN_ILAM,
    //    /// <remarks/>
    //    GHARZOLHASANEH_JARI,
    //    /// <remarks/>
    //    BON_KART_BONYAN_TOSEE_VA_OMRAN_HADI,
    //    /// <remarks/>
    //    HESAB_TASVIEH,
    //    /// <remarks/>
    //    BON_KART_ZIARATI_NAJI_SAFAR,
    //    /// <remarks/>
    //    BON_KART_SAYER,
    //    /// <remarks/>
    //    JARI_TALAEE_BANKHA,
    //    /// <remarks/>
    //    JARI_TALAEE_MOASSESAT_ETEBARI_GHEYREBANKI,
    //    /// <remarks/>
    //    BOLAND_MODDAT,
    //    /// <remarks/>
    //    BOLAND_MODDAT_SAMAN,
    //    /// <remarks/>
    //    KOOTAH_MODDAT_VIZHEH,
    //    /// <remarks/>
    //    KOOTAH_MODDAT_VIZHEH_SAMAN,
    //    /// <remarks/>
    //    TAMIN_AATIEH,
    //    /// <remarks/>
    //    MOSTAMERRI_MADAMOLOMR,
    //    /// <remarks/>
    //    ABER_BANK_TALAEI,
    //    /// <remarks/>
    //    HAMSAR_KART,
    //    /// <remarks/>
    //    KHOOSHE_ZARIN,
    //    /// <remarks/>
    //    KOOTAH_MODDAT_ABER_BANK_SEPID_SEPAH,
    //    /// <remarks/>
    //    SEPORDEH_KOOTAH_MODDAT_YAS,
    //    /// <remarks/>
    //    JARI_TADBIR,
    //    /// <remarks/>
    //    KOOTAH_MODDAT_TADBIR,
    //    /// <remarks/>
    //    BOLAND_MODDAT_YEK_SALEH,
    //    /// <remarks/>
    //    SEPORDE_SARMAYEH_BOLAND_MODDAT_4_SALEH,
    //    /// <remarks/>
    //    RALI_CART_KISH_SEPAH,
    //    /// <remarks/>
    //    KOOTAH_MODDAT_ABER_BANK_CART_MORABEHEH,
    //    /// <remarks/>
    //    TOURIST_CART,
    //    /// <remarks/>
    //    GHARZOLHASANEH_SEPID_SEPAH,
    //    /// <remarks/>
    //    HESAB_KOOTAH_MODDAT_KHASSE_MOTEMARKEZ,
    //    /// <remarks/>
    //    KOOTAH_MODDAT_ABER_BANK_ZENDANIAN,
    //    /// <remarks/>
    //    SEPORDEH_KOOTAH_MODDAT_KHASSE_MOTEMARKEZ,
    //    /// <remarks/>
    //    SEPORDEH_BOLAND_MODDAT_YEK_SALEH_OMID,
    //    /// <remarks/>
    //    TASVIEH_CART_KHARID_SEPAH,
    //    /// <remarks/>
    //    SEPORDE_SARMAYEH_BOLAND_MODDAT_5_SALEH,
    //    /// <remarks/>
    //    CART_REFAHI_VEZART_OMOOR_KHAREJEH,
    //    /// <remarks/>
    //    ABER_BANK_TALAEI_SOLDIERS,
    //    /// <remarks/>
    //    GHARZOLHASANEH_SOLDIERS,
    //    /// <remarks/>
    //    KOOTAH_MODDAT_SOLDIERS,
    //    /// <remarks/>
    //    SEPORDE_KOOTAH_MODDAT_OFOGH,
    //    /// <remarks/>
    //    JARI_BARAN,
    //    /// <remarks/>
    //    JARI_GHALB_SEFID,
    //    /// <remarks/>
    //    SEPORDE_SARMAYEH_BOLAND_MODDAT_1_SALEH,
    //    /// <remarks/>
    //    SEPORDE_SARMAYEH_KOOTAH_MODDAT_3_MAHE,
    //    /// <remarks/>
    //    SEPORDE_SARMAYEH_KOOTAH_MODDAT_4_MAHE,
    //    /// <remarks/>
    //    SEPORDE_SARMAYEH_KOOTAH_MODDAT_6_MAHE,
    //    /// <remarks/>
    //    SEPORDE_SARMAYEH_KOOTAH_MODDAT_9_MAHE,
    //    /// <remarks/>
    //    SEPORDE_SARMAYEH_BOLAND_MODDAT_2_SALEH,
    //    /// <remarks/>
    //    SEPORDE_SARMAYEH_BOLAND_MODDAT_3_SALEH,
    //    /// <remarks/>
    //    SEPORDE_SARMAYEH_KOOTAH_MODDAT_6_MAHE_2,
    //    /// <remarks/>
    //    SEPORDE_SARMAYEH_KOOTAH_MODDAT_COMPANY_PARDAKHT_YAR,
    //    /// <remarks/>
    //    SEPAH_INTERFACE_ACCOUNT,
    //    /// <remarks/>
    //    SAYER_BANKHA,
    //}

    //public enum SepahCardStatusEnum
    //{
    //    COLD,
    //    HOT,
    //    INACTIVE,
    //    INTERNET_BLOCKED,
    //    WARM,
    //    REVOKED
    //}

    //public enum SepahCardProductEnum
    //{
    //    CASH_CARD,
    //    BON_CRAD,
    //    SAFAR_CARD,
    //    GIFT_CARD,
    //    CREDIT_CARD,
    //    CREDIT_GOLD_CARD,
    //    GIFT_CARD_STATIC_PIN,
    //    PRISONER_CARD,
    //    MINISTRY_OF_FOREIGN_AFFAIRS_WELFARE_CARD,
    //    CREDIT_CARD_AVANEGAR,
    //    SEPAH_SHOPPING_CARD_AVANEGAR
    //}

    //public enum CMSCardTypeEnum
    //{
    //    DebitCard = 1,
    //    CreditCard = 2,
    //    GiftCard = 3,
    //    BonCard = 4,
    //    CyberCard = 5,
    //    LoanCard = 6
    //}

    //public enum CMSCardStatusEnum
    //{
    //    Enabled = 1,
    //    Disabled = 2,
    //    Hot = 3,
    //    Expired = 4
    //}

}

using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mediator.ClientInfo.DepositsInquiryByAccountNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));

            if (IsBadRequest(xmlElement))
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                message.EnMessage = "12012";
                dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message);
                dispatcherMessage.ContentType = "text/xml";
            }
            else
            {               
                var iban = xmlElement.GetXmlPropValue("iban");
                var validAccounts = dispatcherMessage.ValidAccounts.ToSafeString().Split(',');
                if (!string.IsNullOrWhiteSpace(dispatcherMessage.ValidAccounts) && !validAccounts.Contains(iban))
                {
                    logger.AccessDeniedForCurrentAccount(iban);
                    dispatcherMessage.EndPointResponse = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                            <S:Header>
                               <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHXACF3ZWJsb2dpYy5hcHAuU3RhdGVtZW50QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk3MDQyNy4xNTcAGndlYmxvZ2ljLmFwcC5BU0FwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA5MTcuNjIxACZ3ZWJsb2dpYy5hcHAuQWNjb3VudE1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODI5Ljk4MwAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDkxNy4zMjQAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NgAA
                              </WorkContext>
                            </S:Header>
                              <S:Body>
                                <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                   <faultcode>ns0:Server</faultcode>
                                   <faultstring>entities.GateException</faultstring>
                                   <detail>
                                      <ns0:GateException xmlns:ns0=""http://ws/"">
                                         <description>دسترسی عملیات درخواستی برای حساب مورد نظر وجود ندارد.</description>
                                         <errorCode>12012</errorCode>
                                         <errorMessage>دسترسی عملیات درخواستی برای حساب مورد نظر وجود ندارد.</errorMessage>
                                         <exceptionDate>{DateTime.Now.ToSepahDate()}</exceptionDate>
                                         <exceptionTime>{DateTime.Now.ToSepahTime()}</exceptionTime>
                                         <refId/>
                                      </ns0:GateException>
                                   </detail>
                                </ns0:Fault>
                             </S:Body>
                      </S:Envelope>";
                    return;
                }

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var userName = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var passWord = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                var fromDate = ReturnDateFormat(xmlElement.GetXmlPropValue("dateFrom"));
                var dateTo = ReturnDateFormat(xmlElement.GetXmlPropValue("dateTo"));
                var uId = Guid.NewGuid();

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                                                <list version=""2"">
                                                                    <usecases username=""{userName}"" password=""{passWord}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                                                        <usecase name=""view-deposit-transactions-by-account-number"">
                                                                            <parameter key=""UID"" value=""{uId}"" type=""constant""/>
                                                                            <parameter key=""accountNumber"" value=""{iban}"" type=""constant""/>
                                                                            <parameter key=""fromDate"" value=""{fromDate}"" type=""constant""/>
                                                                            <parameter key=""toDate"" value=""{dateTo}"" type=""constant""/>
                                                                            <parameter key=""fromTime"" value="""" type=""constant""/>
                                                                            <parameter key=""toTime"" value="""" type=""constant""/>
                                                                            <parameter key=""resultCount"" value="""" type=""constant""/>
                                                                        </usecase>
                                                                    </usecases>
                                                                </list>";
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.SetExtraValue("specialNumber", xmlElement.GetXmlPropValue("specialNumber"));
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var endPointResponse = dispatcherMessage.EndPointResponse;
            var specialNumber = dispatcherMessage.GetExtraValue<string>("specialNumber")?.ToString();
            string result;
            if (string.IsNullOrWhiteSpace(endPointResponse) || string.IsNullOrWhiteSpace(specialNumber))
            {
                var message = await requestManager.GetResultMessageByRsCode(1443);
                message.EnMessage = "12012";
                result = FillFailedTemplateResult(message);
            }
            else
            {
                dynamic serializedResult = null;
                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async (cancellationToken) => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<ResponseModel>());

                if (serializedResult is ResponseModel castModel)
                {
                    var rsCode = castModel.DepositTransactionsInfoVOs[0].RsCode;

                    if (rsCode == "DE_01")
                    {
                        var model = castModel.DepositTransactionsInfoVOs.Where(w => w.SpecialNumber == specialNumber).ToList();
                        if (model.Count > 0)
                            result = FillSuccessTemplateResult(model);
                        else
                        {
                            var message = await requestManager.GetResultMessageByRsCode(1122);
                            message.EnMessage = "1039";
                            result = FillFailedTemplateResult(message);
                        }
                    }
                    else
                    {
                        var firstModel = castModel.DepositTransactionsInfoVOs.SingleOrDefault();
                        var message = new Message
                        {
                            FaMessage = castModel.DepositTransactionsInfoVOs.SingleOrDefault().ErrorMessage,
                            EnMessage = "12012"
                        };
                        result = FillFailedTemplateResult(message, firstModel);
                    }
                }
                else
                {
                    var generalModel = (serializedResult as GeneralVO);
                    var message = new Message {EnMessage = "12012", FaMessage = generalModel.errorMessage};
                    result = FillFailedTemplateResult(message, generalModel);
                }
            }
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "text/xml";

        }
        private bool IsBadRequest(XElement model)
        {
            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("dateFrom")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("dateTo")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("specialNumber")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("iban")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("userName")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("userPassword")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("gateType")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("gateIndex")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("sequence")) ||
                    model.GetXmlPropValue("sequence")?.Length > 8;
        }
        private string ReturnDateFormat(string date)
        {
            return date.Length == 8 ? date.Substring(0, 4) + "/" + date.Substring(4, 2) + "/" + date.Substring(6, 2) : "";
        }
        private string FillSuccessTemplateResult(List<ViewDepositTransactionsInfoVO> model)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                            <S:Header>
                               <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHXACF3ZWJsb2dpYy5hcHAuU3RhdGVtZW50QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk3MDQyNy4xNTcAGndlYmxvZ2ljLmFwcC5BU0FwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA5MTcuNjIxACZ3ZWJsb2dpYy5hcHAuQWNjb3VudE1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODI5Ljk4MwAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDkxNy4zMjQAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NgAA</WorkContext>
                            </S:Header>
                            <S:Body>
                               <ns0:getStatementBySpecialNumberResponse xmlns:ns0=""http://ws/"">
                                   {CreateLoopData(model)}
                               </ns0:getStatementBySpecialNumberResponse>
                            </S:Body>
                      </S:Envelope>";
        }
        private string FillFailedTemplateResult(Message message, ViewDepositTransactionsInfoVO model = null)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                            <S:Header>
                               <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHXACF3ZWJsb2dpYy5hcHAuU3RhdGVtZW50QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk3MDQyNy4xNTcAGndlYmxvZ2ljLmFwcC5BU0FwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA5MTcuNjIxACZ3ZWJsb2dpYy5hcHAuQWNjb3VudE1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODI5Ljk4MwAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDkxNy4zMjQAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NgAA</WorkContext>
                            </S:Header>
                              <S:Body>
                                <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                   <faultcode>ns0:Server</faultcode>
                                   <faultstring>entities.GateException</faultstring>
                                   <detail>
                                      <ns0:GateException xmlns:ns0=""http://ws/"">
                                         <description>{message?.FaMessage ?? ""}</description>
                                         <errorCode>12012</errorCode>
                                         <errorMessage>{message?.FaMessage ?? ""}</errorMessage>
                                         <exceptionDate>{model?.ResponseDateTime?.Substring(0, 10).Replace("/", "") ?? DateTime.Now.ToSepahDate()}</exceptionDate>
                                         <exceptionTime>{(model != null ? (Convert.ToInt32(model?.ResponseDateTime.Substring(model.ResponseDateTime.LastIndexOf("-") + 1, model.ResponseDateTime.Length - model.ResponseDateTime.LastIndexOf("-") - 1).Replace(":", "").Replace(".", "")).ToString()) : DateTime.Now.ToSepahTime())}</exceptionTime>
                                         <refId/>
                                      </ns0:GateException>
                                   </detail>
                                </ns0:Fault>
                             </S:Body>
                      </S:Envelope>";
        }
        private string FillFailedTemplateResult(Message message, GeneralVO model)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                            <S:Header>
                               <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHXACF3ZWJsb2dpYy5hcHAuU3RhdGVtZW50QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk3MDQyNy4xNTcAGndlYmxvZ2ljLmFwcC5BU0FwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA5MTcuNjIxACZ3ZWJsb2dpYy5hcHAuQWNjb3VudE1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODI5Ljk4MwAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDkxNy4zMjQAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NgAA</WorkContext>
                            </S:Header>
                              <S:Body>
                                <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                   <faultcode>ns0:Server</faultcode>
                                   <faultstring>entities.GateException</faultstring>
                                   <detail>
                                      <ns0:GateException xmlns:ns0=""http://ws/"">
                                         <description>{message?.FaMessage ?? ""}</description>
                                         <errorCode>{message?.EnMessage}</errorCode>
                                         <errorMessage>{message?.FaMessage ?? ""}</errorMessage>
                                         <exceptionDate>{model?.responseDateTime?.Substring(0, 10).Replace("/", "") ?? DateTime.Now.ToSepahDate()}</exceptionDate>
                                         <exceptionTime>{Convert.ToInt32(model?.responseDateTime.Substring(model.responseDateTime.LastIndexOf("-") + 1, model.responseDateTime.Length - model.responseDateTime.LastIndexOf("-") - 1).Replace(":", "").Replace(".", "")).ToString() ?? DateTime.Now.ToSepahTime()}</exceptionTime>
                                         <refId/>
                                      </ns0:GateException>
                                   </detail>
                                </ns0:Fault>
                             </S:Body>
                      </S:Envelope>";
        }
        private string CreateLoopData(List<ViewDepositTransactionsInfoVO> models)
        {
            var sb = new StringBuilder();
            int index, operatorCode;
            string tranDesc, coreDate, coreTime;
            foreach (var item in models)
            {
                item.TransactionDate = item?.TransactionDate.ToGregorianDate().ToSafeSepahDate();
                coreDate = item?.OtherValues?.GetValue("coreDate")?.ToSafeSepahDate();
                coreTime = item?.OtherValues?.GetValue("coreTime")?.Replace(":", "").Replace(".", "");
                int.TryParse(item.TransactionDescriptionCode, out index);
                item.TransactionDescriptionCode = GetEnumValue(index);
                tranDesc = !string.IsNullOrEmpty(item.Bed) ? "ENTEGHAL" : !string.IsNullOrEmpty(item.Bes) ? "VARIZ" : item.TransactionDescriptionCode;
                operatorCode = item.OperatorCode.ToZeroDefault().ToSafeInt();
                sb.Append(
                    $@"<return>
                            <accountNumber>{item.AccountNumber.Replace(".", "")}</accountNumber>
                            <acquireCode>{item?.OtherValues?.GetValue("acquireCode").ToZeroDefault()}</acquireCode>
                            <acquireName>{item?.OtherValues?.GetValue("acquireName") ?? ""}</acquireName>
                            <acquirerImd>{item?.OtherValues?.GetValue("acquirerImd").ToZeroDefault()}</acquirerImd>
                            <balanceAmount>{item.BalanceAmount.ToZeroDefault()}</balanceAmount>
                            <bed>{item.Bed.ToZeroDefault()}</bed>
                            <bes>{item.Bes.ToZeroDefault()}</bes>
                            <cardNumber>{item?.OtherValues?.GetValue("cardNumber").ToZeroDefault()}</cardNumber>
                            <coreDate>{ (string.IsNullOrEmpty(coreDate) ? "0" : (coreDate.Length > 8 ? coreDate.Substring(0, 8) : coreDate))}</coreDate>
                            <coreTime>{(string.IsNullOrEmpty(coreTime) ? "0" : (coreTime.Length > 6 ? coreTime.Substring(0, 6) : coreTime))}</coreTime>
                            <docNumber>{item.DocNumber.Split('_').Last()}</docNumber>
                            <gateSequence>{item?.OtherValues?.GetValue("gateSequence").ToZeroDefault()}</gateSequence>
                            <gateType>INTRANET</gateType>
                            <id>0</id>
                            <specialNumber>{item.SpecialNumber.ToZeroDefault()}</specialNumber>
                            <operatorCode>{operatorCode}</operatorCode>
                            <optionalDescription>{item?.OtherValues?.GetValue("optionalDescription")}</optionalDescription>
                            <pursuitNumber>{item.DocNumber.Split('_').Last()}</pursuitNumber>
                            <rrn>{item?.OtherValues?.GetValue("rrn").ToZeroDefault()}</rrn>
                            <sideAccountNumber>{item?.OtherValues?.GetValue("sideAccountNumber").ToZeroDefault()}</sideAccountNumber>
                            <sideCardNumber>{item?.OtherValues?.GetValue("sideCardNumber").ToZeroDefault()}</sideCardNumber>
                            <sideImd>{item?.OtherValues?.GetValue("sideImd").ToZeroDefault()}</sideImd>
                            <sideName>{item?.OtherValues?.GetValue("sideName")}</sideName>
                            <sideNationalCode>{item.SideNationalCode.ToZeroDefault()}</sideNationalCode>
                            <terminalNumber>{item?.OtherValues?.GetValue("terminalNumber")}</terminalNumber>
                            <transactionDate>{item?.TransactionDate}</transactionDate>
                            <transactionDescriptionCode>{tranDesc}</transactionDescriptionCode>
                            <transactionTime>{item?.TransactionTime?.Replace(":", "").Replace(".", "").Substring(0, 6) ?? "0"}</transactionTime>
                    </return>");
            }
            return sb.ToString();
        }
        private string GetEnumValue(int index)
        {
            return Enum.IsDefined(typeof(TransactionDescription), index) ? ((TransactionDescription)index).ToString() : "NOTHING";
        }
        public enum TransactionDescription
        {
            NOTHING = 0,
            TASVIEH_PAYANEH_FOROOSH = 1,
            AGHSAT_KHODRO = 2,
            AMNIBOOS = 3,
            SHETAB = 4,
            AGAHI_BESTANKAR = 5,
            AGAHI_BEDEHKAR = 6,
            AGAHI_PARDAKHT = 7,
            BEDEHKAR_PAYANEH_FOROOSH = 8,
            BEDEHKARAN = 9,
            BARAVAT = 10,
            BARGASHT_SOOD = 11,
            BESTANKARAN_PAYANEH_FOROOSH = 12,
            BE_ADDI = 13,
            BE_MODDATDAR = 14,
            BEIN_VAHEDHA = 15,
            TASVIEH_HESAB = 16,
            HOGHOOGH = 18,
            HAVALEJAT = 19,
            HAVALEH_AZ_WEB = 20,
            HAVALEH_BE_WEB = 21,
            DARAMAD = 22,
            DASTOOR_PARDAKHT = 23,
            SOOD_MODDATDAR = 24,
            SOOD_BOLAND_MODDAT = 25,
            SOOD_SAHAM = 26,
            FISH_NAGHDI = 27,
            GHABZ_AB = 28,
            GHABZ_BARGH = 29,
            GHABZ_TELEPHONE = 30,
            GHABZ_GAZ = 31,
            KARMOZD = 32,
            MOTEFARREGHEH = 33,
            NAGHL_AZ_GHABL = 34,
            HAZINEH = 35,
            VARIZ_GHEST = 36,
            VOSOOLI = 37,
            CHEQUE = 38,
            CHEQUE_NAMABAR = 39,
            PARDAKHT = 40,
            MANDEHGIRI = 42,
            KHARID = 43,
            VARIZ = 44,
            ENTEGHAL = 45,
            SODOOR_YA_TAMDID_CART = 46,
            PARDAKHT_PAYANEH_FOROOSH = 47,
            YARANEH = 48,
            EFTETAH_HESAB = 49,
            SOOD = 50,
            BESTANKARAN = 51,
            EFTETAH_HESAB_AZ_SHOBEH = 52,
            MOJAVVEZ_PARDAKHT = 55,
            KARMOZD_SOORATHESAB = 57,
            SEPORDEH = 58,
            VOJOH_SARGARDAN = 65,
            GHEIREH = 66,
            BARGHASHTI_SHETAB = 68,
            KHARID_PAYANEH_FOROOSH = 69,
            KHARID_VA_BARDASHT_PAYANEH_FOROOSH = 70,
            AGHSAT_MOAVVAGH = 71,
            KARMOZD_ENTEGHAL_AS_HESAB_POSHTIBAN = 72,
            GHOBOOZ_AZ_SHOBEH = 73,
            HAZINEH_DARMAN = 74,
            VARIZ_GOROUHI = 75,
            SATNA = 76,
            PAYA = 77,
            SABT_ASNAD_HESABDARI = 79,
            HAZINEY_ATM_VA_POS = 80,
            JAYEZEH = 81,
            RAFE_MOGHAYERAT_SOROOSH = 82,
            GHABZ_POLICE = 83,
            KHARID_CARD_HADIEH = 84,
            KARMOZD_SMS_SERVICE = 85,
            BARGHASHTI_SATNA_PAYA = 86,
            GHABZ_TELEPHON_HAMRAH = 87,
            AVAREZ_SHAHRDARI = 88,
            TASVIYEH_CART_ETEBARI = 89,
            SHARZH_TELEPHONE = 90,
            GHOBOOZ_MOTEFARREGHEH = 91,
            PARDAKHT_BEDOON_CART = 92,
            VAJHOLELTEZAM = 93,
            GHABZ_OMOOR_MALIYATI = 94,
            KARMOZD_CARD_ETEBARI = 95,
            ARZ = 96,
            ESLAHIEH = 98

        }
    }
}

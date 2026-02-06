using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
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

namespace Mediator.CIF.GetTransactionBySpecialNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
                if (IsBadRequest(xmlElement))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    message.EnMessage = "UNSUCCESSFUL";
                    dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message);
                    dispatcherMessage.ContentType = "text/xml";
                }
                else
                {
                    var mediatorOptions = dispatcherMessage.ApiOptions;
                    var userName = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                    var passWord = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                    var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                    var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                    var requestModel = RequestModel.Set(xmlElement);
                    var fromDate = ReturnDateFormat(requestModel.DateFrom);
                    var dateTo = ReturnDateFormat(requestModel.DateTo);
                    var uId = Guid.NewGuid();
                    dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                                                <list version=""2"">
                                                                    <usecases username=""{userName}"" password=""{passWord}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                                                        <usecase name=""view-deposit-transactions-by-account-number"">
                                                                            <parameter key=""UID"" value=""{uId}"" type=""constant""/>
                                                                            <parameter key=""accountNumber"" value=""{requestModel.AccountNumber}"" type=""constant""/>
                                                                            <parameter key=""fromDate"" value=""{fromDate}"" type=""constant""/>
                                                                            <parameter key=""toDate"" value=""{dateTo}"" type=""constant""/>
                                                                            <parameter key=""fromTime"" value="""" type=""constant""/>
                                                                            <parameter key=""toTime"" value="""" type=""constant""/>
                                                                            <parameter key=""resultCount"" value="""" type=""constant""/>
                                                                        </usecase>
                                                                    </usecases>
                                                                </list>";
                    dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                    dispatcherMessage.SetExtraValue("specialNumber", requestModel.SpecialNumber);
                }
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
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var endPointResponse = dispatcherMessage.EndPointResponse;
                var specialNumber = dispatcherMessage.GetExtraValue<string>("specialNumber");
                string result;
                if (string.IsNullOrWhiteSpace(endPointResponse) || string.IsNullOrWhiteSpace(specialNumber))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1443);
                    message.EnMessage = "UNSUCCESSFUL";
                    result = FillFailedTemplateResult(message);
                }
                else
                {
                    dynamic serializedResult = null;
                    await Policy<dynamic>
                      .Handle<InvalidOperationException>()
                      .FallbackAsync(async cancellationToken => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                      .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<ResponseModel>());

                    if (serializedResult is ResponseModel responseModel)
                    {
                        var rsCode = responseModel.DepositTransactionsInfoVOs[0].RsCode;
                        if (rsCode == "DE_01")
                        {
                            var model = responseModel.DepositTransactionsInfoVOs.Where(w => w.SpecialNumber == specialNumber).ToList();
                            if (model.Count > 0)
                            {
                                result = FillSuccessTemplateResult(model);
                            }
                            else
                            {
                                var message = await requestManager.GetResultMessageByRsCode(1122);
                                message.EnMessage = "NOT_EXIST_RECORD";
                                result = FillFailedTemplateResult(message);
                            }
                        }
                        else
                        {
                            var firstModel = responseModel.DepositTransactionsInfoVOs.SingleOrDefault();
                            var message = new Message
                            {
                                EnMessage = "UNSUCCESSFUL",
                                FaMessage = firstModel?.ErrorMessage ?? "خطای داخلی سیستم بانکی"
                            };
                            result = FillFailedTemplateResult(message);
                        }
                    }
                    else
                    {
                        var castModel = (serializedResult as GeneralVO);

                        var message = new Message
                        {
                            FaMessage = string.IsNullOrWhiteSpace(castModel?.errorMessage) ?
                            (await requestManager.GetThirdPartyResultMessages("Core", castModel?.rsCode)).FaMessage : castModel.errorMessage,
                            EnMessage = "UNSUCCESSFUL"
                        };
                        result = FillFailedTemplateResult(message);
                    }
                }
                dispatcherMessage.EndPointResponse = result;
                dispatcherMessage.ContentType = "text/xml";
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
                dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message);
                dispatcherMessage.FlowState = false;
            }
        }

        private bool IsBadRequest(XElement model)
        {
            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg0")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg1")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg2")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg3")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg4")) ||
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg5")) ||
                    IsBadAccountType(model.GetXmlPropValue("arg1"));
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
                               <ns0:getTransactionBySpecialNumberResponse xmlns:ns0=""http://ws.sepah.com/"">
                                   {CreateLoopData(model)}
                               </ns0:getTransactionBySpecialNumberResponse>
                            </S:Body>
                      </S:Envelope>";
        }
        private string FillFailedTemplateResult(Message message)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <S:Header>
                            <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdpACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTcxMjE1LjI2MAAA</WorkContext>
                        </S:Header>
                        <S:Body>
                           <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                              <faultcode>ns0:Server</faultcode>
                              <faultstring>com.sepah.entities.model.GateException</faultstring>
                              <detail>
                                 <ns0:GateException xmlns:ns0=""http://ws.sepah.com/"">
                                    <description>{message?.FaMessage}</description>
                                    <errorCode>{message?.EnMessage}</errorCode>
                                 </ns0:GateException>
                              </detail>
                           </ns0:Fault>
                        </S:Body>
                        </S:Envelope>";

        }

        private string CreateLoopData(List<ViewDepositTransactionsInfoVO> models)
        {
            var sb = new StringBuilder();
            foreach (var item in models)
            {
                //TODO Must Change
                //<docNumber>{item.DocNumber.ToSafeNullEmpty("0")}</docNumber >
                //<pursuitNumber>{item?.OtherValues?.GetValue("pursuitNumber").ToSafeNullEmpty("0")}</pursuitNumber>
                //<operatorCode>{item.OperatorCode.ToSafeNullEmpty("0")}</operatorCode >

                int.TryParse(item.TransactionDescriptionCode, out var index);
                item.TransactionDescriptionCode = GetEnumValue(index);
                var tranDesc = !string.IsNullOrEmpty(item.Bed) ? "ENTEGHAL" : !string.IsNullOrEmpty(item.Bes) ? "VARIZ" : item.TransactionDescriptionCode;
                sb.Append(
                    $@"<return>
                            <accountNumber>{item?.AccountNumber.ToSafeNullEmpty("0").Replace(".", "").ToSafeLong()}</accountNumber>
                            <acquireCode>{item?.OtherValues?.GetValue("acquireCode").ToSafeNullEmpty("")}</acquireCode>
                            <acquireName>{item?.OtherValues?.GetValue("acquireName").ToSafeNullEmpty("")}</acquireName>
                            <acquirerImd>{item?.OtherValues?.GetValue("acquirerImd").ToSafeNullEmpty("0")}</acquirerImd>
                            <balanceAmount>{item?.BalanceAmount.ToSafeNullEmpty("0")}</balanceAmount>
                            <bed>{item?.Bed.ToSafeNullEmpty("0")}</bed>
                            <bes>{item?.Bes.ToSafeNullEmpty("0")}</bes>
                            <cardNumber>{item?.OtherValues?.GetValue("cardNumber").ToSafeNullEmpty("0")}</cardNumber>
                            <coreDate>{item?.OtherValues?.GetValue("coreDate")?.Replace("/", "").Substring(0, 8).ToSafeNullEmpty("0")}</coreDate>
                            <coreTime>{item?.OtherValues?.GetValue("coreTime")?.Replace(":", "").Replace(".", "").Substring(0, 6).ToSafeNullEmpty("0")}</coreTime>
                            <docNumber>{item.DocNumber.Split('_').Last()}</docNumber>
                            <gateSequence>{item?.OtherValues?.GetValue("gateSequence").ToSafeNullEmpty("0")}</gateSequence>
                            <gateType>{item?.OtherValues?.GetValue("gateType").ToSafeNullEmpty("INTRANET")}</gateType>
                            <id>0</id>
                            <specialNumber>{item.SpecialNumber.ToSafeNullEmpty("")}</specialNumber>
                            <operatorCode>{item.OperatorCode.ToZeroDefault().ToSafeInt()}</operatorCode>
                            <optionalDescription>{item?.OtherValues?.GetValue("optionalDescription").ToSafeNullEmpty("")}</optionalDescription>
                            <pursuitNumber>{item.DocNumber.Split('_').Last()}</pursuitNumber>
                            <rrn>{item?.OtherValues?.GetValue("rrn").ToSafeNullEmpty("")}</rrn>
                            <sideAccountNumber>{item?.OtherValues?.GetValue("sideAccountNumber").ToSafeNullEmpty("")}</sideAccountNumber>
                            <sideCardNumber>{item?.OtherValues?.GetValue("sideCardNumber").ToSafeNullEmpty("0")}</sideCardNumber>
                            <sideImd>{item?.OtherValues?.GetValue("sideImd").ToSafeNullEmpty("0")}</sideImd>
                            <sideName>{item?.OtherValues?.GetValue("sideName").ToSafeNullEmpty("")}</sideName>
                            <sideNationalCode>{item.SideNationalCode.ToSafeNullEmpty("0")}</sideNationalCode>
                            <terminalNumber>{item?.OtherValues?.GetValue("terminalNumber").ToSafeNullEmpty("")}</terminalNumber>
                            <transactionDate>{item?.TransactionDate?.Replace("/", "").Substring(0, 8).ToSafeNullEmpty("0")}</transactionDate>
                            <transactionDescriptionCode>{tranDesc}</transactionDescriptionCode>
                            <transactionTime>{item?.TransactionTime?.Replace(":", "").Replace(".", "").Substring(0, 6).ToSafeNullEmpty("0")}</transactionTime>
                        </return>"
                    );
            }
            return sb.ToString();
        }
        private string GetEnumValue(int index)
        {
            return Enum.IsDefined(typeof(TransactionDescription), index) ? ((TransactionDescription)index).ToString() : "NOTHING";
        }
        private bool IsBadAccountType(string type)
        {
            switch (type)
            {
                case "OTHER": return false;
                case "JARI_TALAEI": return false;
                case "KOOTAH_MODDAT_ABER_BANK": return false;
                case "GHARZOLHASANEH_ABER_BANK": return false;
                case "SAFAR_CART": return false;
                case "CART_HADIEYH": return false;
                case "JARI_DOLATI": return false;
                case "BOLAND_MODDAT": return false;
                case "ABER_BANK_TALAEI": return false;
                case "CART_ETEBARI": return false;
                default: return true;
            }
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

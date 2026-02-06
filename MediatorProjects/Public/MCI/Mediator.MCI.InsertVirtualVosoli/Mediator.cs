using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Diagnostics;

namespace Mediator.MCI.InsertVirtualVosoli
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<Request>();
                var hasError = false;
                var rsCode = -2;

                if (requestItem.P_bank?.Length != 2 || requestItem.P_bank?.ToSafeDigit() != requestItem.P_bank)
                {
                    rsCode = 8;
                    hasError = true;
                }

                if (!hasError && (requestItem.P_bill_id?.Length != 13 || requestItem.P_bill_id?.ToSafeDigit() != requestItem.P_bill_id || requestItem.P_bill_id.Substring(0, 1) == "0"))
                {
                    rsCode = 22;
                    hasError = true;
                }

                if (!hasError && (requestItem.P_payment_id?.Length > 13 || requestItem.P_payment_id?.ToSafeDigit() != requestItem.P_payment_id))
                {
                    rsCode = -2;
                    hasError = true;
                }

                if (!hasError && (requestItem.P_ref_code?.Length > 6 || requestItem.P_ref_code?.ToSafeDigit() != requestItem.P_ref_code))
                {
                    rsCode = -2;
                    hasError = true;
                }

                if (!hasError && (requestItem.P_branch?.Length > 6 || requestItem.P_branch?.ToSafeDigit() != requestItem.P_branch))
                {
                    rsCode = 21;
                    hasError = true;
                }

                if (!hasError && (requestItem.P_channel_type?.Length != 2 || requestItem.P_channel_type?.ToSafeDigit() != requestItem.P_channel_type) ||
                                   !Enum.IsDefined(typeof(Channeltype), requestItem.P_channel_type.ToSafeInt()))
                {
                    rsCode = 24;
                    hasError = true;
                }

                if (!hasError && (requestItem.P_pay_date?.Length != 6 || requestItem.P_pay_date?.ToSafeSepahDate() != requestItem.P_pay_date))
                {
                    rsCode = 23;
                    hasError = true;
                }

                //var P_pay_date = DateTime.TryParseExact(requestItem.P_pay_date, "yyMMdd", new CultureInfo("fa-IR"), DateTimeStyles.None, out DateTime pay_date);

                if (!hasError && (requestItem.P_send_date?.Length != 6 || requestItem.P_send_date?.ToSafeSepahDate() != requestItem.P_send_date))
                {
                    rsCode = 9;
                    hasError = true;
                }

                //var P_send_date = DateTime.TryParseExact(requestItem.P_send_date, "yyMMdd", new CultureInfo("fa-IR"), DateTimeStyles.None, out DateTime send_date);

                if (hasError)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("MCI", rsCode.ToString());

                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = message.RsCode == 1,
                        message.RsCode,
                        Message = message.FaMessage

                    }.ToJson();
                    return;
                }

                var enabledCache = SystemSettings.RequestManagerOptions.MediatorOptions["MCITokenCacheEnable"].ToSafeBool();
                var getTokenFromCache = SystemSettings.RequestManagerOptions.MediatorOptions["MCITokenDirectFromCache"].ToSafeBool();
                string token = string.Empty;

                if (enabledCache && getTokenFromCache)
                {
                    var stopWatch = Stopwatch.StartNew();

                    token = await cacheService.GetKey<string>("MCIToken");

                    stopWatch.Stop();

                    logger.MediatorInFlowData($"ReadTokenDirectFromCache:{stopWatch.ElapsedMilliseconds}ms");
                }
                else
                {
                    token = dispatcherMessage.GetExtraValue<string>("MCIToken");
                    logger.MediatorInFlowData("ReadTokenFromExtra");
                }

                if (string.IsNullOrEmpty(token))
                {
                    logger.MediatorInFlowData("Token Null Return To Mediator GetToken");
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.MCI.GetToken", StringComparison.OrdinalIgnoreCase));
                    return;
                }

                var userName = SystemSettings.RequestManagerOptions.MediatorOptions["MCIUsername"];

                var requestXml = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ns=""http:/10.20.8.200:8014/"">
                                       <soapenv:Header>
                                          <ns:AuthHeader>
                                             <ns:UserName>{userName}</ns:UserName>
                                             <ns:Password>{token}</ns:Password>
                                          </ns:AuthHeader>
                                       </soapenv:Header>
                                       <soapenv:Body>
                                          <ns:InsertVirtualVosoli>
                                             <ns:p_bank>{requestItem.P_bank}</ns:p_bank>
                                             <ns:p_pay_date>{requestItem.P_pay_date}</ns:p_pay_date>
                                             <ns:p_bill_id>{requestItem.P_bill_id}</ns:p_bill_id>
                                             <ns:p_payment_id>{requestItem.P_payment_id}</ns:p_payment_id>
                                             <ns:p_ref_code>{requestItem.P_ref_code}</ns:p_ref_code>
                                             <ns:p_branch>{requestItem.P_branch}</ns:p_branch>
                                             <ns:p_channel_type>{requestItem.P_channel_type}</ns:p_channel_type>
                                             <ns:p_send_date>{requestItem.P_send_date}</ns:p_send_date>
                                          </ns:InsertVirtualVosoli>
                                       </soapenv:Body>
                                    </soapenv:Envelope>";

                dispatcherMessage.SecondaryBodyBytes = requestXml.ConvertToBytes();
                dispatcherMessage.ContentType = "text/xml";
                dispatcherMessage.EndPointModel.MethodName = "";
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
                var xmlElement = XElement.Load(new MemoryStream(Encoding.UTF8.GetBytes(dispatcherMessage.EndPointResponse)));
                var faultstring = xmlElement.GetXmlPropValue("faultstring");
                var xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(dispatcherMessage.EndPointResponse);
                var body = xmlDoc.GetElementsByTagName("Body");
                JsonConvert.SerializeObject(body);
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();
                Message message;

                if (!string.IsNullOrEmpty(faultstring))
                {
                    message = await requestManager.GetResultMessageByRsCode(815);
                    var enabledCache = SystemSettings.RequestManagerOptions.MediatorOptions["MCITokenCacheEnable"].ToSafeBool();
                    if (enabledCache)
                    {
                        await cacheService.DeleteKey("MCIToken");
                        logger.MediatorOutFlowData("MciTokenUnAuthDeleteKeyFromRedis");
                    }
                }
                else if (response != null && response.Body.InsertVirtualVosoliResponse.InsertVirtualVosoliResult.String.Count > 1)
                    message = await requestManager.GetThirdPartyResultMessages("MCI", response.Body?.InsertVirtualVosoliResponse?.InsertVirtualVosoliResult?.String?.FirstOrDefault());
                else
                    message = await requestManager.GetResultMessageByRsCode(0);

                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = message.RsCode == 1,
                    message.RsCode,
                    Message = message.FaMessage
                }.ToJson();

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }

    enum Channeltype
    {
        ATM = 2,
        Branch = 3,
        Intranet = 5,
        SMS = 6,
        TelephoneBank = 7,
        Daryaft = 8,
        BankPardakht = 9,
        WebKiosk = 13,
        Pos = 14,
        Internet = 59,
        Jiring = 70
    }
}

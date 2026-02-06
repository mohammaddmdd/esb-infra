using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using System.Text.RegularExpressions;


namespace Mediator.Api.BillReceiptAc
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var mediatorOptions = await requestManager.GetMediatorServiceOptions();
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestObject>();
                ValidateRequest(request);
                if (!dispatcherMessage.RequestHeaders.ContainsKey("SOAPAction"))
                    dispatcherMessage.RequestHeaders.Add("SOAPAction", new[] { $"http://tempuri.org/GetTempBAnkArrival" });
                else
                    dispatcherMessage.RequestHeaders["SOAPAction"] = new[] { $"http://tempuri.org/GetTempBAnkArrival" };

                string username = mediatorOptions["BillreceiptAcUsername"];
                string password = mediatorOptions["BillreceiptAcPassword"];

                var sendingXml =
                $@"<?xml version=""1.0"" encoding=""utf-8""?>
                <soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
                  <soap:Body>
                    <GetTempBAnkArrival xmlns=""http://tempuri.org/"">
                      <Str_Username>{username}</Str_Username>
                      <Str_Password>{password}</Str_Password>
                      <str_billId>{request.BillId}</str_billId>
                      <str_paymentId>{request.PaymentId}</str_paymentId>
                      <int_bank>{request.Bank}</int_bank>
                      {(string.IsNullOrWhiteSpace(request.ChannelType) ? $@"<int_channelType xsi:nil=""true""></int_channelType>" : $@"<int_channelType>{request.ChannelType}</int_channelType>")}
                      <int_payDate>{request.PayDate}</int_payDate>
                      <str_payTime>{request.PayTime}</str_payTime>
                      <str_refCode>{request.RefCode}</str_refCode>
                      <lng_amount>{request.Amount}</lng_amount>
                      <str_chanelTypeCode>{request.ChanelTypeCode}</str_chanelTypeCode>
                    </GetTempBAnkArrival>
                  </soap:Body>
                </soap:Envelope>";
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                dispatcherMessage.SecondaryBodyBytes = sendingXml.ConvertToBytes();
            }
            catch (MediatorException ex)
            {                
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InflowExc", ex);
                throw new MediatorException("InflowExc", 0);
            }
        }

        private void ValidateRequest(RequestObject request)
        {
            var pattern = new Regex(@"\d\d\d\d/\d\d/\d\d \d\d:\d\d:\d\d");
            if (request.BillId.Length != 13)
                throw new MediatorException("Invalid BillId", 1038);
            if (request.PaymentId.Length > 13)
                throw new MediatorException("Invalid PaymentId", 1038);
            if (!pattern.IsMatch(request.PayDateTime) || request.PayDateTime.Length != 19 || !PersianDateTimeHelper.TryParse(request.PayDateTime.Insert(request.PayDateTime.Length, ".000"), out _))
                throw new MediatorException("Invalid PayDateTime", 1038);
            if (!int.TryParse(request.Bank, out _))
                throw new MediatorException("Invalid Bank", 1038);
            if (!string.IsNullOrWhiteSpace(request.ChannelType) && !int.TryParse(request.ChannelType, out _))
                throw new MediatorException("Invalid ChannelType", 1038);
            if (!long.TryParse(request.Amount, out _))
                throw new MediatorException("Invalid Amount", 1038);
            if (string.IsNullOrWhiteSpace(request.ChannelType) && string.IsNullOrWhiteSpace(request.ChanelTypeCode))
                throw new MediatorException("Both ChannelType and ChanelTypeCode can not be null or empty", 1038);

        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var endPointResponse = dispatcherMessage.EndPointResponse;
                if (string.IsNullOrWhiteSpace(endPointResponse))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1443);
                    dispatcherMessage.EndPointResponse = ReturnResult(false, message.FaMessage, message.RsCode);
                    dispatcherMessage.FlowState = false;
                }
                else
                {
                    var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();
                    var result = response.Body.GetTempBAnkArrivalResponse.GetTempBAnkArrivalResult;
                    var message = await requestManager.GetThirdPartyResultMessages("Bargh", result.ErrCode);
                    if (result.ErrCode == "0")
                        dispatcherMessage.EndPointResponse = ReturnResult(true, message.FaMessage, message.RsCode);
                    else
                        dispatcherMessage.EndPointResponse = ReturnResult(false, result.ErrMessage, message.RsCode);
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private string ReturnResult(bool isSuccessful, string message, int rsCode)
        {
            return new
            {
                IsSuccess = isSuccessful,
                RsCode = rsCode,
                Message = message,
            }.ToJson();
        }
    }
}

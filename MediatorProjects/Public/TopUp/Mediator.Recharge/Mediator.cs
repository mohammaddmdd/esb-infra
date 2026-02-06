using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Text;

namespace Mediator.Recharge
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);            
            var topUpToken = dispatcherMessage.GetExtraValue<string>("TopUpToken");
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { topUpToken });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new string[] { topUpToken };

            var requestData = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:eref=""http://erefill.nokia.com"">
                                    <soapenv:Header/>
                                    <soapenv:Body>
                                     <eref:processRequest>
                                         <ETIRequest>
                                            <eref:RequestMessage>989351111118:10000:22222|989351111118</eref:RequestMessage>
                                            <eref:ClientID></eref:ClientID>
                                            <eref:Password></eref:Password>
                                            <eref:Parameters>
                                            <eref:Parameter>
                                            <eref:key>ext_tid</eref:key>
                                            <eref:value>1234567890</eref:value>
                                            </eref:Parameter>
                                            <eref:Parameter>
                                            <eref:key>ext_id</eref:key>
                                            <eref:value>BankID1</eref:value>
                                            </eref:Parameter>
                                            <eref:Parameter>
                                            <eref:key>ext_name</eref:key>
                                            <eref:value>Bank Name1</eref:value>
                                            </eref:Parameter>
                                            <eref:Parameter>
                                            <eref:key>ext_date</eref:key>
                                            <eref:value>2010-07-14T12:21:58.000Z</eref:value>
                                            </eref:Parameter>
                                            </eref:Parameters>
                                        </ETIRequest>
                                     </eref:processRequest>
                                   </soapenv:Body>
                                 </soapenv:Envelope>";

            dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(requestData);
            dispatcherMessage.HttpMethod = HttpMethodType.Get;
            dispatcherMessage.ContentType = "application/json";
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string result = "";
            //var model = dispatcherMessage.EndPointResponse.JsonDeserialize<ReTopUpSaleResponse>();

            //if (model.Message == "Authorization has been denied for this request.")
            //{
            //    var mediatorOptions = await requestManager.GetMediatorServiceOptions();
            //    var key = mediatorOptions["TopUpUsername"] + "-TopUpToken";
            //    await cacheService.DeleteKey(key);
            //    //return to previous mediator 
            //    dispatcherMessage.MediatorIndex--;
            //    return;
            //}
            //var message = await requestManager.GetThirdPartyResultMessages("TopUp-MCI", model.ResultCode.ToString());
            //if (model.ResultCode == 0 && model.TransactionID != null)
            //    result = SetSuccessResult(message.FaMessage, message.RsCode, model.TransactionID, model.SaleID);
            //else if (model.ResultCode == 0)
            //    result = SetUnSuccessResult(model.ErrorMsg, 1064);
            //else
            //    result = SetUnSuccessResult(message.FaMessage, message.RsCode);

            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/json";
        }
        private string SetSuccessResult(string message, int rsCode, string transactionID, string saleId)
        {
            return new
            {
                IsSuccess = true,
                RsCode = rsCode,
                Message = message,
                TransactionId = transactionID,
                SaleId = saleId
            }.ToJson();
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
    }
}

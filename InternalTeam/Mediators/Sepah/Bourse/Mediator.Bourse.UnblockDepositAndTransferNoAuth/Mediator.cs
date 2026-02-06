using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Bourse.UnblockDepositAndTransferNoAuth
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                string requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var model = requestContent.JsonDeserialize<RequestModel>();
                model.Timestamp = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff");
                model.TransactionId = Guid.NewGuid().ToString();

                var xmlObject = $@"<?xml version=""1.0"" encoding=""utf-8""?>
                                <soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
                                <soap:Header/>
                                  <soap:Body>
                                      <UnblockDepositAndTransferWithoutAuthentication xmlns=""http://tempuri.org/"">
                                         <request>{model.ToJson()}</request>
                                         <clientAddress>{model.ClientAddress}</clientAddress>
                                      </UnblockDepositAndTransferWithoutAuthentication>
                                </soap:Body>
                               </soap:Envelope>";
                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(xmlObject);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var model = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>();
                var response = model.Body.Response.Result.JsonDeserialize<Response>();

                if (response.IsSuccess)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Bourse", response.MessageCode.ToString());
                    dispatcherMessage.EndPointResponse = new SuccessResult().Set(message, response).ToJson();
                    dispatcherMessage.ContentType = "application/json";
                }
                else
                {
                    var rsCode = response?.MessageCode != 0 ? response?.MessageCode : 5;
                    await FaieldResult(dispatcherMessage, requestManager, rsCode,response.Message);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                await FaieldResult(dispatcherMessage, requestManager, 6,null);
            }
        }

        private async Task FaieldResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager, int? rsCode, string responseMessage )
        {
            rsCode = rsCode == null ? 4000 : rsCode;
            var message = await requestManager.GetThirdPartyResultMessages("Bourse", rsCode.ToString());
            message.FaMessage= string.IsNullOrEmpty(responseMessage)?message.FaMessage: responseMessage;
            dispatcherMessage.EndPointResponse = new BaseResultModel().Set(message).ToJson();
            dispatcherMessage.ContentType = "application/json";
        }
    }
}

using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Collections.Generic;
using System.Text;
using System;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.InternetPackActivation
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            var requestModel = requestContent.JsonDeserialize<RequestModel>();

            var getTran = await dispatcherMessage.GetTransactionId(null,TransactionState.Unkown);
            if (!getTran.IsSuccess)
                throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);

            var mediatorOptions = await requestManager.GetMediatorServiceOptions();
            string username = mediatorOptions["IrancellClientUsername"];
            string password = mediatorOptions["IrancellClientPassword"];
            string originatingMsisdn = mediatorOptions["IrancellOriginatingMsisdn"];
            string transactionPin = mediatorOptions["IrancellTransactionPin"];
            var requestTimestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");

            var requestXml = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ws=""http://ws.adapter.imp.erefill.sixdee.com/"">
   <soapenv:Header/>
   <soapenv:Body>
      <ws:processRequest>
         <!--Optional:-->
         <ClientRequest>
            <FeatureId>OfferActivation</FeatureId>
            <ClientTxnId>{getTran.RequestTransactionId}</ClientTxnId> 
            <ChannelId>6</ChannelId>
            <ClientUsername>{username}</ClientUsername> 
            <ClientPassword>{password}</ClientPassword> 
            <RequestTimestamp>{requestTimestamp}</RequestTimestamp>
            <OriginatingMsisdn>{originatingMsisdn}</OriginatingMsisdn> 
            <DestinationMsisdn>{requestModel.DestinationMsisdn}</DestinationMsisdn> 
            <TransactionPin>{transactionPin}</TransactionPin> 
            <TransactionAmount>{requestModel.TransactionAmount}</TransactionAmount> 
            <Details>              
              <Param>
                  <Name>ext_id</Name>
			<Value>{requestModel.ChannelId}</Value>			
               </Param>
               <Param>
                  <Name>ext_name</Name>
			<Value>{requestModel.ChannelName}</Value>			
               </Param>
               <Param>
                  <Name>autoRenewal_flag</Name> 
                  <Value>{requestModel.AutoRenewalFlag}</Value>
               </Param>
               <Param>
                  <Name>offer_id</Name>
                  <Value>{requestModel.OfferId}</Value> 
               </Param>
            </Details>
         </ClientRequest>
      </ws:processRequest>
   </soapenv:Body>
</soapenv:Envelope>
";

            dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(requestXml);
            dispatcherMessage.ContentType = "text/xml";
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                string result;
                var model = XmlHelper.CreateInstanceFromXml<ClientResponse>(dispatcherMessage.EndPointResponse, true);

                if (model.ResultCode == 0 && model.CommandStatus == "OK")
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    result = SetEndPointResult(message.FaMessage, message.RsCode, model.ClientTxnId, true);
                }
                else
                    result = SetEndPointResult(model.ResponseMessage, 0, model.ClientTxnId, false);

                dispatcherMessage.EndPointResponse = result;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message,ex);
                throw new MediatorException(ex.Message,0);
            }
        }

        private string SetEndPointResult(string message, int rsCode, string transactionId, bool isSuccess)
        {
            return new
            {
                IsSuccess = isSuccess,
                RsCode = rsCode,
                Message = message,
                TransactionId = transactionId
            }.ToJson();
        }
    }
}

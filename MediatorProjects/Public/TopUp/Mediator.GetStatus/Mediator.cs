using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using System.Text;
using System;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.GetStatus
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

            if ((string.IsNullOrEmpty(requestModel.TransactionId) && string.IsNullOrEmpty(requestModel.TxnId)) ||
                (!string.IsNullOrEmpty(requestModel.TransactionId) &&
                 !(await requestManager.CheckTransactionIdFormat(requestModel.TransactionId, dispatcherMessage.Client)).IsSuccess))
                throw new MediatorException("Input data is wrong", 1038);

            var tranId = string.IsNullOrEmpty(requestModel.TransactionId)
                ? requestModel.TxnId
                : requestModel.TransactionId;
            //var getTran = await dispatcherMessage.GetTransactionId();
            //if (!getTran.IsSuccess)
            //    if (!string.IsNullOrEmpty(requestModel.TransactionId) && getTran.Message.RsCode != 1056)
            //        throw new MediatorException(getTran.Message.FaMessage, getTran.Message.RsCode);

            string username = SystemSettings.RequestManagerOptions.MediatorOptions["IrancellClientUsername"];
            string password = SystemSettings.RequestManagerOptions.MediatorOptions["IrancellClientPassword"];
            string originatingMsisdn = SystemSettings.RequestManagerOptions.MediatorOptions["IrancellOriginatingMsisdn"];
            string transactionPin = SystemSettings.RequestManagerOptions.MediatorOptions["IrancellTransactionPin"];
            var requestTimestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");

            var requestXml = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ws=""http://ws.adapter.imp.erefill.sixdee.com/"">
   <soapenv:Header/>
   <soapenv:Body>
      <ws:processRequest>
         <!--Optional:-->
         <ClientRequest>
            <FeatureId>GETSTATUS</FeatureId>
            <ClientTxnId>{tranId}</ClientTxnId>
            <ChannelId>6</ChannelId>
            <ClientUsername>{username}</ClientUsername>
            <ClientPassword>{password}</ClientPassword>
            <RequestTimestamp>{requestTimestamp}</RequestTimestamp>
            <OriginatingMsisdn>{originatingMsisdn}</OriginatingMsisdn>
            <DestinationMsisdn>{requestModel.MobileNumber}</DestinationMsisdn>
            <TransactionPin>{transactionPin}</TransactionPin>
            <TransactionAmount/>
            <!--Optional:-->
            <ProfileId/>
            <!--Optional:-->
            <Details>
               <!--Zero or more repetitions:-->
              <Param>
                  <Name>ext_tid</Name>
                  <Value>{requestModel.TransactionId}</Value>
              </Param>
               <Param>
                  <Name>tid</Name>  
                  <Value>{requestModel.TxnId}</Value>
               </Param>
             </Details>
         </ClientRequest>
      </ws:processRequest>
   </soapenv:Body>
</soapenv:Envelope>";

            dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(requestXml);
            dispatcherMessage.ContentType = "text/xml";
        }


        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var model = XmlHelper.CreateInstanceFromXml<ClientResponse>(dispatcherMessage.EndPointResponse, true);
                string result;
                if (model.CommandStatus.ToLower() == "ok")
                {
                    var validationResult = IsResponseSuccess(model.ResponseMessage);
                    if (validationResult.isSuccess)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        result = SetEndPointResult(message.FaMessage, message.RsCode, validationResult.TransactionId, validationResult.TxnId);
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1641);
                        result = new
                        {
                            IsSuccess = false,
                            message.RsCode,
                            Message = message.FaMessage,
                            validationResult.TransactionId,
                            validationResult.TxnId
                        }.ToJson();
                    }
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    result = new
                    {
                        IsSuccess = false,
                        RsCode = 0,
                        Message = message.FaMessage
                    }.ToJson();
                }

                dispatcherMessage.EndPointResponse = result;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                throw new MediatorException(ex.Message, 0);
            }
        }

        private (bool isSuccess, string TxnId, string TransactionId) IsResponseSuccess(string responseMessage)
        {
            var response = responseMessage.SplitString(" ");
            bool check = false, process = false, notify = false;
            string txnId = "", transactionId = "";
            for (var index = 0; index < response.Length; index++)
            {
                if (response[index].Contains("CHECK"))
                    check = response[index + 1] == "1";
                else if (response[index].Contains("NOTIFY"))
                    process = response[index + 1] == "1";
                else if (response[index].Contains("PROCESS"))
                    notify = response[index + 1] == "1";
                else if (response[index].Trim() == "TID:")
                    txnId = response[index + 1].Trim();
                else if (response[index].Contains("BANK_TID"))
                    transactionId = response[index + 1].Trim();
            }
            return (isSuccess: check && process && notify, txnId, transactionId);
        }

        private string SetEndPointResult(string message, int rsCode, string transactionId, string txnId)
        {
            return new
            {
                IsSuccess = true,
                RsCode = rsCode,
                Message = message,
                TransactionId = transactionId,
                TxnId = txnId
            }.ToJson();
        }
    }
}

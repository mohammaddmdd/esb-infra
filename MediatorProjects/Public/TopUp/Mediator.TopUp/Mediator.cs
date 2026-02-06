using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Text;
using System;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.TopUp
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

            if (IsBadRequest(requestModel))
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                var result = new
                {
                    IsSuccess = false,
                    message.RsCode,
                    Message = message.FaMessage,
                }.ToJson();
                dispatcherMessage.EndPointResponse = result;
                return;
            }

            var getTran = await dispatcherMessage.GetTransactionId();
            if (!getTran.IsSuccess)
                throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);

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
            <FeatureId>TOPUP</FeatureId>
            <ClientTxnId>{getTran.RequestTransactionId}</ClientTxnId> 
            <ChannelId>6</ChannelId>
            <ClientUsername>{username}</ClientUsername> 
            <ClientPassword>{password}</ClientPassword> 
            <RequestTimestamp>{requestTimestamp}</RequestTimestamp>
            <OriginatingMsisdn>{originatingMsisdn}</OriginatingMsisdn> 
            <DestinationMsisdn>{requestModel.MobileNumber}</DestinationMsisdn> 
            <TransactionPin>{transactionPin}</TransactionPin> 
            <TransactionAmount>{requestModel.Amount}</TransactionAmount> 
            <ProfileId>{requestModel.ChargeType}</ProfileId>
            <Details>              
               <Param>
                  <Name>ext_id</Name>
			<Value>{requestModel.TerminalType}</Value>			
               </Param>
               <Param>
                  <Name>ext_name</Name>
			<Value>{requestModel.TerminalName}</Value>			
               </Param>
               <Param>
                  <Name>ext_date</Name>
                  <Value></Value>
               </Param>
            </Details>
         </ClientRequest>
      </ws:processRequest>
   </soapenv:Body>
</soapenv:Envelope>";
            dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(requestXml);
            dispatcherMessage.ContentType = "text/xml";

            var topUpTransactionDetail = new IrancellTopUpTransaction
            {
                TransactionId = getTran.TransactionId,
                Amount = requestModel.Amount,
                MobileNumber = requestModel.MobileNumber,
                ChargeType = requestModel.ChargeType,
                TerminalName = requestModel.TerminalName,
                TerminalType = requestModel.TerminalType.ToString()
            };

            dispatcherMessage.Transactions.Add(new Transaction<IrancellTopUpTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, topUpTransactionDetail, TransactionKind.IrancellTopup));
        }

        private bool IsBadRequest(RequestModel requestModel)
        {
            requestModel.TerminalName = requestModel.Terminal.FirstOrDefault(x => x.Key == requestModel.TerminalType).Value;
            return !requestModel.Terminal.Keys.Contains(requestModel.TerminalType);
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                string result;
                var model = XmlHelper.CreateInstanceFromXml<ClientResponse>(dispatcherMessage.EndPointResponse, true);

                var transaction = dispatcherMessage.Transactions.Last();
                var transactionObject = (IrancellTopUpTransaction)transaction.TransactionObject;
                Message message;
                if (model.ResultCode == 0 && model.CommandStatus.ToUpper() == "OK")
                {
                    message = await requestManager.GetResultMessageByRsCode(1);
                    transactionObject.Message = message.FaMessage;
                    transactionObject.TransactionDate = DateTime.Now.Date.GetShamsiDateString().AddSlashToDateString() + " " + DateTime.Now.ToString("hh:mm:ss");
                    result = SetEndPointResult(message.FaMessage, message.RsCode, model, transactionObject.TransactionDate);
                }
                else
                {
                    message = await requestManager.GetThirdPartyResultMessages("Topup-Irancell", model.ResultCode.ToString());
                    transactionObject.Message = model.ResponseMessage;
                    result = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        Message = message.FaMessage,
                    }.ToJson();
                }
                transaction.RsCode = message.RsCode;
                transactionObject.RefillTransactionId = model.ResponseTxnId;
                transactionObject.IsSuccess = message.RsCode == 1;
                transactionObject.ErrorCode = model.ResultCode.ToString();


                dispatcherMessage.EndPointResponse = result;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                throw new MediatorException(ex.Message, 0);
            }
        }

        private string SetEndPointResult(string message, int rsCode, ClientResponse model, string transactionDate)
        {
            var responseMessage = model.ResponseMessage.SplitString(";");
            string chargeAmount = "", mobileNumber = "", newBalance = "", chargeType = "";
            foreach (var item in responseMessage)
            {
                if (item.Contains("Amount"))
                    chargeAmount = item.SplitString(":")[1].Trim().SplitString(" ")[0];
                else if (item.Contains("To"))
                    mobileNumber = item.SplitString(":")[1].Trim();
                else if (item.Contains("Balance"))
                    newBalance = item.SplitString(":")[1].Trim().SplitString(" ")[0];
                else if (item.Contains("Profile"))
                    chargeType = item.SplitString(":")[1].Trim();
            }
            return new
            {
                IsSuccess = true,
                RsCode = rsCode,
                Message = message,
                TransactionId = model.ClientTxnId,
                ChargeType = chargeType,
                TxnId = model.ResponseTxnId,
                NewBalance = newBalance,
                ChargeAmount = chargeAmount,
                MobileNumber = mobileNumber,
                TransactionDate = transactionDate
            }.ToJson();
        }
    }
}

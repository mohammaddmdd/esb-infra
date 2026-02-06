using Mediator.Shaparak.ReverseTransaction.End.Helpers;
using Mediator.Shaparak.ReverseTransaction.End.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Net;

//ESBEX-3926
namespace Mediator.Shaparak.ReverseTransaction.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            if (dispatcherMessage.StatusCode == HttpStatusCode.RequestTimeout)
            {
                var message = await requestManager.GetResultMessageByRsCode(804);
                dispatcherMessage.EndPointResponse = Result.Create(message.RsCode, message.FaMessage, false).ToSafeJson();
                dispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
            }
            else
            {
                var reverseJson = dispatcherMessage.GetExtraValue<string>("ReverseTransactionResponse");
                if (string.IsNullOrWhiteSpace(reverseJson))
                {
                    var switchResponse = dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.IPG");
                    if (!string.IsNullOrWhiteSpace(switchResponse))
                    {
                        logger.LogInformation($"ReversSwitchIpgResponse Is :{switchResponse.ToSafeJson()}");
                        var amount = dispatcherMessage.GetExtraValue<string>("ShaparakAmount").ToSafeString();
                        var shaparakTrackingNumber = dispatcherMessage.GetExtraValue<string>("ShaparakTrackingNumber");
                        var switchIpgResponse = switchResponse.JsonDeserialize<SwitchIpgResponse>();
                        logger.LogInformation($"switchIpgResponse Is :{switchIpgResponse.ToSafeJson()}");
                        reverseJson = IPGResponse.Create(switchIpgResponse, amount, shaparakTrackingNumber).ToSafeJson();
                        logger.LogInformation($"reverseJson Is :{reverseJson.ToSafeJson()}");
                    }
                    else
                    {
                        logger.LogInformation("ReversSwitchIpgResponse Is Null");
                        var message = await requestManager.GetResultMessageByRsCode(0);
                        dispatcherMessage.EndPointResponse = Result.Create(message.RsCode, message.FaMessage, false).ToSafeJson();
                        dispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
                        dispatcherMessage.ContentType = "application/json";
                        return;
                    }
                }

                var reverseModel = reverseJson.JsonDeserialize<IPGResponse>();
                logger.LogInformation($"reverseModel Is :{reverseModel.ToSafeJson()}");

                Response shaparakRequestModel;

                reverseModel.TrackingNumber = dispatcherMessage.GetExtraValue<string>("ShaparakTrackingNumber");
                reverseModel.Amount = dispatcherMessage.GetExtraValue<string>("ShaparakAmount");

                if (reverseModel.IsSuccess)
                {
                    shaparakRequestModel = Response.Create(reverseModel.TrackingNumber, 1, reverseModel.Amount.ToSafeInt());
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(reverseModel.RsCode);
                    var (errorCode, parameterName) = GetShaparakErrorCode(reverseModel.RsCode);

                    var err = new List<Errors> { Errors.Create(errorCode, message.EnMessage, string.Empty, string.Empty, parameterName) };
                    shaparakRequestModel = Response.Create(reverseModel.TrackingNumber, 2, err);

                    var transaction = dispatcherMessage.Transactions.Last();

                    logger.LogInformation($"TransactionObject Is :{transaction.TransactionObject.ToSafeJson()}");

                    var isSwitchIpg = dispatcherMessage.GetExtraValue<bool>("Ex-Shaparak-IsSwitchIpg").ToSafeBool();
                    if (!isSwitchIpg)
                    {
                        var transactionObject = (TransferCardTransaction)transaction.TransactionObject;
                        transactionObject.Error = shaparakRequestModel.errors.ToSafeJson();
                    }
                    else
                    {
                        //var transactionObject = (IpgTransaction)transaction.TransactionObject;
                    }
                }

                dispatcherMessage.EndPointResponse = shaparakRequestModel.ToJson();
            }

            dispatcherMessage.ContentType = "application/json";
        }

        #region PrivateMethods

        private (int errorCode, string parameterName) GetShaparakErrorCode(int rsCode)
        {
            var shaparakMapping = new Dictionary<int, List<(int rsCode, string parameter)>>();
            CommonHelper.AddToShaparakMapping(shaparakMapping, 19, 2, "originalTransaction");
            CommonHelper.AddToShaparakMapping(shaparakMapping, 11, 3, string.Empty);
            var errorCode = shaparakMapping.FirstOrDefault(x => x.Value.Select(v => v.rsCode).Contains(rsCode));
            if (errorCode.Value == null)
                return (11, string.Empty);
            return (errorCode.Key, errorCode.Value.FirstOrDefault(x => x.rsCode == rsCode).parameter);
        }

        #endregion
    }
}

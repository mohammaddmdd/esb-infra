using Mediator.Shaparak.TransferCardToCard.End.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Shaparak.TransferCardToCard.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            Response shaparakResponseModel;

            var transactionDateTime = dispatcherMessage.GetExtraValue<DateTime>("GetCardInformationTransactionDate");
            var transactionDate = ConvertStringDateToTotalMilliseconds(transactionDateTime.ToSafeString(), out _);
            var srtRegistrationDate = dispatcherMessage.GetExtraValue<string>("TransactionRegistrationDate");
            var registrationDate = ConvertStringDateToTotalMilliseconds(srtRegistrationDate, out _);

            var transactionResponse = dispatcherMessage.GetExtraValue<string>("TransactionResponse");
            var isSwitchIpg = dispatcherMessage.GetExtraValue<bool>("Ex-Shaparak-IsSwitchIpg").ToSafeBool();
            if (string.IsNullOrWhiteSpace(transactionResponse) && isSwitchIpg)
            {
                var switchResponse = dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.IPG");
                if (!string.IsNullOrWhiteSpace(switchResponse))
                {
                    logger.LogInformation($"TransferSwitchIpgResponse Is :{switchResponse.ToSafeJson()}");
                    var amount = dispatcherMessage.GetExtraValue<int>("ShaparakAmount").ToSafeString();
                    var shaparakTrackingNumber = dispatcherMessage.GetExtraValue<string>("ShaparakTrackingNumber");
                    var switchIpgResponse = switchResponse.JsonDeserialize<SwitchIpgResponse>();
                    transactionResponse = IPGResponse.Create(switchIpgResponse, amount, shaparakTrackingNumber).ToSafeJson();
                }
                else
                {
                    logger.LogInformation("TransferSwitchIpgResponse Is Null");

                    shaparakResponseModel = Response.Create(registrationDate, dispatcherMessage.GetExtraValue<string>("ShaparakTrackingNumber"), 0, new List<Errors>());
                    dispatcherMessage.EndPointResponse = shaparakResponseModel.ToJson();
                    dispatcherMessage.ContentType = "application/json";
                    return;
                }
            }

            var requestItem = transactionResponse?.JsonDeserialize<IPGResponse>();

            requestItem.Amount = dispatcherMessage.GetExtraValue<int>("ShaparakAmount").ToSafeString();
            requestItem.TrackingNumber = dispatcherMessage.GetExtraValue<string>("ShaparakTrackingNumber");

            if (requestItem.IsSuccess)
            {
                shaparakResponseModel = Response.Create(requestItem, string.Empty, registrationDate, transactionDate, status: 1);
            }
            else if (requestItem.RsCode != 28)
            {
                var message = await requestManager.GetResultMessageByRsCode(requestItem.RsCode);
                var error = GetShaparakErrorCode(requestItem.RsCode, logger);
                var err = Errors.Create(error.errorCode, message.EnMessage, "", "", error.parameterName);

                shaparakResponseModel = Response.Create(registrationDate, requestItem.TrackingNumber, 2, new List<Errors> { err });
                FillTransactionErrorData(dispatcherMessage, shaparakResponseModel.errors, isSwitchIpg);
            }
            else
            {
                shaparakResponseModel = Response.Create(registrationDate, requestItem.TrackingNumber, 0, new List<Errors>());
            }

            dispatcherMessage.EndPointResponse = shaparakResponseModel.ToJson();
            dispatcherMessage.ContentType = "application/json";
        }

        #region PrivateMethods

        private void FillTransactionErrorData(IDispatcherMessage dispatcherMessage, List<Errors> errors, bool isSwitchIpg)
        {
            if (dispatcherMessage.Transactions.AnyNotNull())
            {
                var transaction = dispatcherMessage.Transactions.Last();
                if (!isSwitchIpg)
                {
                    var transfer = (TransferCardTransaction)transaction.TransactionObject;
                    transfer.Error = errors.ToJson();
                }
                //else
                //{
                //    var ipg = (IpgTransaction)transaction.TransactionObject;
                //    //ipg.Error = errors.ToJson();
                //}                
            }
        }

        private (int errorCode, string parameterName) GetShaparakErrorCode(int rsCode, ILogger logger)
        {
            try
            {
                var shaparakMapping = new Dictionary<int, List<(int rsCode, string parameter)>>();
                shaparakMapping.Add(0, new List<(int, string)> { (2, ""), (3, ""), (4, ""), (5, ""), (6, ""), (8, ""), (9, ""), (11, ""), (12, ""), (14, ""), (15, ""), (16, ""), (17, ""), (18, ""), (24, ""), (25, ""), (27, ""), (33, ""), (34, ""), (35, ""), (36, ""), (37, ""), (40, ""), (41, ""), (42, "") });
                shaparakMapping.Add(2, new List<(int, string)> { (1038, "") });
                shaparakMapping.Add(3, new List<(int, string)> { (23, "") });
                shaparakMapping.Add(4, new List<(int, string)> { (7, ""), (43, ""), (45, "") });
                shaparakMapping.Add(5, new List<(int, string)> { (1066, ""), (31, ""), (13, "amount"), (48, "staticPinAmount") });
                shaparakMapping.Add(6, new List<(int, string)> { (1214, ""), (29, "destinationPAN") });
                shaparakMapping.Add(7, new List<(int, string)> { (26, "accountBalance") });
                shaparakMapping.Add(11, new List<(int, string)> { (20, ""), (0, ""), (51, ""), (52, ""), (53, "") });
                shaparakMapping.Add(13, new List<(int, string)> { (21, ""), (22, "") });
                shaparakMapping.Add(15, new List<(int, string)> { (49, "") });
                shaparakMapping.Add(16, new List<(int, string)> { (30, ""), (10, "pin"), (32, "pin") });
                shaparakMapping.Add(18, new List<(int, string)> { (16, "sourcePAN"), (8, "destinationPAN"), (9, "destinationPAN"), (19, "destinationPAN") });
                shaparakMapping.Add(19, new List<(int, string)> { (38, "expiryDate") });

                var errorCode = shaparakMapping.FirstOrDefault(x => x.Value.Select(v => v.rsCode).Contains(rsCode));

                return (errorCode.Key, errorCode.Value.FirstOrDefault(x => x.rsCode == rsCode).parameter);
            }
            catch (Exception)
            {
                logger.LogWarning($"MappingNotFound RsCode:{rsCode}");
                return (11, "");
            }
        }

        private static long ConvertStringDateToTotalMilliseconds(string srtTransactionDate, out DateTime ipgTransactionDate)
        {
            DateTime.TryParse(srtTransactionDate, out ipgTransactionDate);
            DateTime sourceDate = new DateTime(1970, 1, 1);
            TimeSpan span = ipgTransactionDate.ToUniversalTime() - sourceDate;
            return (long)span.TotalMilliseconds;
        }

        #endregion
    }
}

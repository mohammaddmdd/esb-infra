using System.Net;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Shaparak.GetCardInformation.End.Models;
using Mediator.Shaparak.GetCardInformation.End.Shared;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Shaparak.GetCardInformation.End.Helpers;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Mediator.Shaparak.GetCardInformation.End.Models.SubModels;
using Mediator.Shaparak.GetCardInformation.End.Extensions;

//ESBEX-3926
namespace Mediator.Shaparak.GetCardInformation.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var switchResponse = dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.IPG");
            SwitchIpgResponse switchIpgResponse = null;
            var transferCardTransactionResponse = string.Empty;
            if (!string.IsNullOrWhiteSpace(switchResponse))
            {
                switchIpgResponse = switchResponse.JsonDeserialize<SwitchIpgResponse>();
            }


            var refNumber = dispatcherMessage.GetExtraValue<string>("ReferenceNumber") ?? switchIpgResponse?.ResultData?.RefNumber.ToSafeString();
            if (refNumber.Length < 8)
                refNumber = refNumber.PadLeft(8, '0');

            Response shaparakResponseModel;
            var unqReferenceNumber = dispatcherMessage.GetExtraValue<string>("UnqReferenceNumber") ?? switchIpgResponse?.ResultData?.UnqReferenceNumber;
            var srtRegistrationDate = dispatcherMessage.GetExtraValue<string>("TransactionRegistrationDate");
            var cardInformation = dispatcherMessage.GetExtraValue<string>("CardInformationTransaction");
            var trackingNumber = dispatcherMessage.GetExtraValue<string>("ShaparakTrackingNumber");
            var srtTransactionDate = dispatcherMessage.GetExtraValue<string>("TransactionDate") ?? switchIpgResponse?.ResultData?.TransDate;
            var referenceNumber = refNumber;
            var cardHolderName = dispatcherMessage.GetExtraValue<string>("CardHolderName") ?? switchIpgResponse?.ResultData?.Name;
            var isSuccess = dispatcherMessage.GetExtraValue<bool?>("IsSuccess") ?? switchIpgResponse?.IsSuccess.ToSafeBool();
            var stan = dispatcherMessage.GetExtraValue<string>("Stan") ?? switchIpgResponse?.ResultData?.SeqNumber.ToSafeString();
            var rsCode = dispatcherMessage.GetExtraValue<int?>("RsCode") ?? switchIpgResponse?.RsCode;

            var transactionDate = srtTransactionDate.ToTotalMilliseconds();
            var registrationDate = srtRegistrationDate.ToTotalMilliseconds();

            if (isSuccess.ToSafeBool())
            {
                var amount = dispatcherMessage.GetExtraValue<int>("ShaparakAmount");

                shaparakResponseModel = Response.Create(string.Empty, unqReferenceNumber, amount, cardHolderName, registrationDate, referenceNumber, stan.ToSafeInt(), 1, trackingNumber, transactionDate);
                
                if (dispatcherMessage.ApiOptions.TryGetValue(MediatorConst.UseCache, out var useCacheStr) && useCacheStr.ToSafeBool())
                {

                    var approvalCode = shaparakResponseModel.approvalCode;
                    var expireTime = dispatcherMessage.ApiOptions[MediatorConst.expireTime].ToSafeInt();
                    var cachedCardInformation = cardInformation.JsonDeserialize<TransferCardTransactionResponse>();
                    var cardInformationTrxDate = CommonHelper.ParseDate(srtTransactionDate);

                    if (!string.IsNullOrWhiteSpace(approvalCode))
                    {
                        var cacheItem = new EsbCacheItemModel
                        {
                            CacheKey = $"{MediatorConst.RedisKey}:{Convert.ToInt64(approvalCode).ToSafeString()}",
                            ExpireTime = TimeSpan.FromMinutes(expireTime),
                            EsbCacheItem = new EsbCacheItem
                            {
                                Response = RedisDataResponse.Create(cachedCardInformation, shaparakResponseModel, cardInformationTrxDate).ToSafeJson(),
                                Content_Type = MediatorConst.JsonContentType,
                                CacheDateTime = DateTime.Now,
                                StatusCode = HttpStatusCode.OK
                            },
                            RequestId = dispatcherMessage.RequestId,
                        };
                        await requestManager.SetRequestCache(cacheItem, dispatcherMessage, true);
                    }
                }
            }
            else if (rsCode != 28)
            {
                var message = await requestManager.GetResultMessageByRsCode(rsCode.ToSafeInt());
                var (errorCode, parameterName) = GetShaparakErrorCode(rsCode.ToSafeInt());
                var err = Errors.Create(errorCode, message.EnMessage, string.Empty, string.Empty, parameterName);
                shaparakResponseModel = Response.Create(trackingNumber, registrationDate, 2, new List<Errors> { err });

                var transaction = dispatcherMessage.Transactions.Last();
                var isSwitchIpg = dispatcherMessage.GetExtraValue<bool>("Ex-Shaparak-IsSwitchIpg").ToSafeBool();
                if (!isSwitchIpg)
                {
                    var transactionObject = (TransferCardTransaction)transaction.TransactionObject;
                    transactionObject.Error = shaparakResponseModel.errors.ToJson();
                }
                else
                {
                    //var transactionObject = (IpgTransaction)transaction.TransactionObject;
                    //transactionObject.Error = shaparakResponseModel.errors.ToJson();
                }
            }
            else
            {
                shaparakResponseModel = Response.Create(trackingNumber, registrationDate, 0, new List<Errors>());
            }
            dispatcherMessage.EndPointResponse = shaparakResponseModel.ToJson();
            dispatcherMessage.ContentType = "application/json";
        }

        #region PrivateMethods

        private static (int errorCode, string parameterName) GetShaparakErrorCode(int rsCode)
        {
            var shaparakMapping = new Dictionary<int, List<(int rsCode, string parameter)>>();
            shaparakMapping.Add(0, new List<(int, string)> { (2, ""), (3, ""), (4, ""), (5, ""), (6, ""), (8, ""), (9, ""), (11, ""), (12, ""), (14, ""), (15, ""), (16, ""), (17, ""), (18, ""), (24, ""), (25, ""), (27, ""), (33, ""), (34, ""), (35, ""), (36, ""), (37, ""), (40, ""), (41, ""), (42, "") });
            shaparakMapping.Add(2, new List<(int, string)> { (1038, "") });
            shaparakMapping.Add(3, new List<(int, string)> { (23, ""), (1214, "trackingNumber") });
            shaparakMapping.Add(4, new List<(int, string)> { (7, ""), (10, ""), (32, ""), (43, ""), (45, "") });
            shaparakMapping.Add(5, new List<(int, string)> { (1066, ""), (31, ""), (13, "") });
            shaparakMapping.Add(6, new List<(int, string)> { (30, ""), (39, ""), (29, "destinationPAN") });
            shaparakMapping.Add(7, new List<(int, string)> { (26, "") });
            shaparakMapping.Add(11, new List<(int, string)> { (20, ""), (0, "") });
            shaparakMapping.Add(13, new List<(int, string)> { (21, ""), (22, "") });
            shaparakMapping.Add(15, new List<(int, string)> { (49, "") });
            shaparakMapping.Add(18, new List<(int, string)> { (8, "destinationPAN"), (9, "destinationPAN"), (19, "destinationPAN") });
            shaparakMapping.Add(19, new List<(int, string)> { (38, "") });

            var errorCode = shaparakMapping.FirstOrDefault(x => x.Value.Select(v => v.rsCode).Contains(rsCode));

            return (errorCode.Key, errorCode.Value.FirstOrDefault(x => x.rsCode == rsCode).parameter);
        }

        #endregion
    }
}

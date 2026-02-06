using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Security.Cryptography;
using System.Text;

namespace Mediator.VerifySatna
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
				var requestContent = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");
                if (string.IsNullOrEmpty(requestContent))
                    requestContent = dispatcherMessage.BodyBytes.ConvertToString();

                var requestItem = requestContent.JsonDeserialize<VerifySatnaRequest>();

                var checkTrx = await requestManager.CheckTransactionIdExistanse(requestItem.TransactionId, dispatcherMessage.Client, dispatcherMessage.RequestId);
				if (!checkTrx.IsExists && !requestItem.OtherDBChecked && (!string.IsNullOrWhiteSpace(dispatcherMessage.ApiOptions["EsbOracleDbUrl"]) && !string.IsNullOrWhiteSpace(dispatcherMessage.ApiOptions["EsbSqlDbUrl"])))
				{
					var dbType = SystemSettings.RequestManagerOptions.DbType;
					string anotherEsbDbTypeUrl = string.Empty;
					if (dbType.ToLower() == "sql")
						anotherEsbDbTypeUrl = dispatcherMessage.ApiOptions["EsbOracleDbUrl"];
					else if (dbType.ToLower() == "oracle")
						anotherEsbDbTypeUrl = dispatcherMessage.ApiOptions["EsbSqlDbUrl"];
					else
						throw new MediatorException($"Invalid dbType: {dbType}", 1038);

					requestItem.OtherDBChecked = true;
					dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(requestItem.ToJson());
					dispatcherMessage.EndPointModel.EndPointUri = anotherEsbDbTypeUrl.TrimEnd('/') + $"{dispatcherMessage.RequestResponse.RequestUrl}";

					var sign = SignRequest(dispatcherMessage, "11111111-1111-1111-1111-111111111111");

					if (!dispatcherMessage.RequestHeaders.TryAdd("Signature", new string[] { sign }))
						dispatcherMessage.RequestHeaders["Signature"] = new string[] { sign };

					return;
				}
                var isCommingFromExternal = dispatcherMessage.GetExtraValue<bool>("IsCommingFromExternal");
				if (!checkTrx.IsSuccess && !checkTrx.IsExists)
                    throw new MediatorException("Check input TransactionId", checkTrx.RsCode);
                else if (checkTrx.Response.State != TransactionState.Verified &&
                    checkTrx.Response.State != TransactionState.VerifyPending &&
                    checkTrx.Response.State != TransactionState.Success && (isCommingFromExternal == false) )
                    throw new MediatorException($"Invalid state for Verify satna. State: {checkTrx.Response.State}", 5366);

                var notifObj = new NotifTransaction
                {
                    Id = requestItem.TransactionId,
                    Body = requestContent,
                    NotifKind = NotificationKind.satna
                };

                var notif = new Transaction<NotifTransaction>(requestItem.TransactionId, dispatcherMessage.ClientId, notifObj, TransactionKind.Notification);
                dispatcherMessage.Transactions.Add(notif);

                if (requestItem.IsAsync)
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        RsCode = 1,
                        IsSuccess = true,
                        Message = "عمليات با موفقيت انجام شد",
                    }.ToJson();
                    dispatcherMessage.IsPreMediationStep = true;
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);

                    var responseObject = JObject.Parse(checkTrx.Response.Body).Properties().ToDictionary(x => x.Name, x => x.Value);
                    var transactionId = responseObject.FirstOrDefault(t => t.Key.ToLower() == "transactionid").Value;
                    var transactionDate = responseObject.FirstOrDefault(t => t.Key.ToLower() == "transactiondate").Value;
                    var userReferenceNumber = responseObject.FirstOrDefault(t => t.Key.ToLower() == "userreferencenumber").Value;
                    var amount = responseObject.FirstOrDefault(t => t.Key.ToLower() == "amount").Value;
                    var recieverName = responseObject.FirstOrDefault(t => t.Key.ToLower() == "recievername").Value;
                    var recieverlastName = responseObject.FirstOrDefault(t => t.Key.ToLower() == "recieverlastname").Value;
                    var destinationDepNum = responseObject.FirstOrDefault(t => t.Key.ToLower() == "destinationdepnum").Value;

                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = true,
                        Message = message.FaMessage,
                        message.RsCode,
                        Amount = amount,
                        RecieverName = recieverName,
                        RecieverlastName = recieverlastName,
                        DestinationDepNum = destinationDepNum,
                        UserReferenceNumber = userReferenceNumber,
                        TransactionDate = transactionDate,
                        TransactionId = transactionId
                    }.ToJson();
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("DeserializeErr", 0);
            }
        }

		public string SignRequest(DispatcherMessage dispatcherMessage, string apiKey)
		{

			var cs = new CspParameters { KeyContainerName = apiKey };
			var rsa = new RSACryptoServiceProvider(cs);

			if (!string.IsNullOrWhiteSpace(SystemSettings.PrivateKey))
				rsa.FromXmlString(SystemSettings.PrivateKey);

			var dataToSign = Encoding.UTF8.GetBytes($"{dispatcherMessage.RequestResponse.HttpMethod.ToString().ToUpper()}#{dispatcherMessage.RequestResponse.RequestUrl}#{apiKey}#{dispatcherMessage.SecondaryBodyBytes.ConvertToString()}");

			var signedData = rsa.SignData(dataToSign, new SHA1CryptoServiceProvider());

			var base64String = Convert.ToBase64String(signedData);
			return base64String;
		}
	}
}

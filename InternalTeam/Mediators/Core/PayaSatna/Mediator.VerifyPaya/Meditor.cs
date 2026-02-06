using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Newtonsoft.Json.Linq;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Text;
using System.Security.Cryptography;

namespace Mediator.VerifyPaya
{
    public class Meditor : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
				dispatcherMessage.IsPreMediationStep = true;
                var requestContent = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");
                if (string.IsNullOrEmpty(requestContent))
                    requestContent = dispatcherMessage.BodyBytes.ConvertToString();

                var request = requestContent.JsonDeserialize<VerifyPayaRequest>();

                var checkTrx = await requestManager.CheckTransactionIdExistanse(request.TransactionId, dispatcherMessage.Client, dispatcherMessage.RequestId);
				if (!checkTrx.IsExists && !request.OtherDBChecked && (!string.IsNullOrWhiteSpace(dispatcherMessage.ApiOptions["EsbOracleDbUrl"]) && !string.IsNullOrWhiteSpace(dispatcherMessage.ApiOptions["EsbSqlDbUrl"])))
				{
					var dbType = SystemSettings.RequestManagerOptions.DbType;
					string anotherEsbDbTypeUrl = string.Empty;
					if (dbType.ToLower() == "sql")
						anotherEsbDbTypeUrl = dispatcherMessage.ApiOptions["EsbOracleDbUrl"];
					else if (dbType.ToLower() == "oracle")
						anotherEsbDbTypeUrl = dispatcherMessage.ApiOptions["EsbSqlDbUrl"];
					else
						throw new MediatorException($"Invalid dbType: {dbType}", 1038);

					request.OtherDBChecked = true;
					dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(request.ToJson());
					dispatcherMessage.EndPointModel.EndPointUri = anotherEsbDbTypeUrl.TrimEnd('/') + $"{dispatcherMessage.RequestResponse.RequestUrl}";

					var sign = SignRequest(dispatcherMessage, "11111111-1111-1111-1111-111111111111");

					if (!dispatcherMessage.RequestHeaders.TryAdd("Signature", new string[] { sign }))
						dispatcherMessage.RequestHeaders["Signature"] = new string[] { sign };

					return;
				}

				if (!checkTrx.IsSuccess && !checkTrx.IsExists)
                    throw new MediatorException("Check input TransactionId", checkTrx.RsCode);
                else if (checkTrx.Response.State != TransactionState.Verified && 
                    checkTrx.Response.State != TransactionState.VerifyPending &&
                    checkTrx.Response.State != TransactionState.Success)
                    throw new MediatorException($"Invalid state for Verify paya. State: {checkTrx.Response.State}", 5121);

                if (checkTrx.Response.State != TransactionState.Verified)
                {
                    var notifObj = new NotifTransaction
                    {
                        Id = request.TransactionId,
                        Body = requestContent,
                        NotifKind = NotificationKind.Paya,
                    };

                    var notif = new Transaction<NotifTransaction>(request.TransactionId, dispatcherMessage.ClientId, notifObj, TransactionKind.Notification);
                    dispatcherMessage.Transactions.Add(notif);
                }
                if (request.IsAsync)
                {


                    dispatcherMessage.EndPointResponse = new
                    {
                        RsCode = 1,
                        IsSuccess = true,
                        Message = "عمليات با موفقيت انجام شد",
                    }.ToJson();

                }
                else
                {
                    var responseObject  = JObject.Parse(checkTrx.Response.Body).Properties().ToDictionary(x=> x.Name ,x=> x.Value);
                    var transactionId = responseObject.FirstOrDefault(t => t.Key.ToLower() == "transactionid").Value;
                    var transactionDate = responseObject.FirstOrDefault(t => t.Key.ToLower() == "transactiondate").Value;
                    dispatcherMessage.EndPointResponse = new
                    {
                        RsCode = 1,
                        IsSuccess = true,
                        Message = "عمليات با موفقيت انجام شد",
                        TransactionId = transactionId, 
                        TransactionDate =transactionDate
                    }.ToJson();
                }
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

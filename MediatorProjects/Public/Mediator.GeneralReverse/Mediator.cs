using System;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Security.Cryptography;
using MySqlX.XDevAPI;

namespace Mediator.GeneralReverse
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestType>();

            request.TransactionId = string.IsNullOrWhiteSpace(request.TransactionId) ? request.UID?.Trim() : request.TransactionId?.Trim();
            if (string.IsNullOrWhiteSpace(request.TransactionId))
                throw new MediatorException("Invalid input", 1038);

            //var validationResult = await requestManager.CheckTransactionIdFormat(request.TransactionId, dispatcherMessage.Client);
            //if (!validationResult.IsSuccess)
            //    throw new MediatorException("Check input TransactionId", validationResult.rsCode);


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

            if (!checkTrx.IsSuccess || !checkTrx.IsExists)
                throw new MediatorException("Check input TransactionId", checkTrx.RsCode);
            else if ((checkTrx.Response.State == TransactionState.Verified || checkTrx.Response.State == TransactionState.VerifyPending) && !request.ForceReverse)
                throw new MediatorException("Invalid state for Reverse", 1118);
            else if (checkTrx.Response.State == TransactionState.InProgress)
                throw new MediatorException("Invalid state for Reverse", 1975);
            else if (!checkTrx.Response.Reversible && !request.ForceReverse)
                throw new MediatorException("Cannot reverse irreversible trx", 1029);
			else if (!checkTrx.Response.ReversibleByClient)
				throw new MediatorException("Cannot reverse IrReversibleByClient trx", 1029);

			var token = "";
            if (dispatcherMessage.RequestHeaders.TryGetValue("accessToken", out var tokenHeader))
                token = tokenHeader.FirstOrDefault();

            if (request.IsAsync)
            {
                logger.MediatorInFlowData("Req IsAsync");

                if (request.ForceReverse)
                    throw new MediatorException("Can not Force Reverse Async Req", 5002);

                var tranObject = new ReverseTransactionModel
                {
                    EsbRequestZone = dispatcherMessage.RequestResponse.EsbRequestZone,
                    RequestUrl = dispatcherMessage.RequestResponse.RequestUrl,
                    ModuleId = dispatcherMessage.RequestResponse.Module.Id,
                    ModuleApiId = dispatcherMessage.RequestResponse.Module.RequestModuleApi.Id, 
                    MetaData = !string.IsNullOrEmpty(token) ? token : null,         
                };

                var transaction = new Transaction<ReverseTransactionModel>(request.TransactionId, dispatcherMessage.ClientId, tranObject, TransactionKind.Reverse);
                dispatcherMessage.Transactions.Add(transaction);

                dispatcherMessage.EndPointResponse = new
                {
                    RsCode = 1,
                    Message = "عمليات با موفقيت انجام شد",
                    IsSuccess = true,
                }.ToJson();
            }
            else
            {
                logger.MediatorInFlowData($"Req with reqId : {dispatcherMessage.RequestId} IsSync");

                if (!dispatcherMessage.RequestHeaders.ContainsKey("RequestId"))
                    dispatcherMessage.RequestHeaders.Add("RequestId", new[] { dispatcherMessage.RequestId });
                else
                    dispatcherMessage.RequestHeaders["RequestId"] = new[] { dispatcherMessage.RequestId };



                dispatcherMessage.SecondaryBodyBytes =
                    Encoding.UTF8.GetBytes(new
                    {
                        dispatcherMessage.RequestId,
                        request.ForceReverse,
                        request.TransactionId,
                        token
                    }.ToSafeJson());
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
        }

        private class RequestType
        {
            public string TransactionId { get; set; }
            public string UID { get; set; }
            public bool IsAsync { get; set; } = true;
            public bool ForceReverse { get; set; } = false;
            public bool OtherDBChecked { get; set; }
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

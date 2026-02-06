using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Charging.CharityPayment
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                var token = dispatcherMessage.GetExtraValue<string>("BillChargeToken");
                if (string.IsNullOrEmpty(token))
                {
                    MoveToPrevMediatorToGetValidToken(dispatcherMessage);
                    return;
                }

                AddTokenToHeader(dispatcherMessage, token);

                var (guid, senderName, productId) = await GetPropertiesFromConfig(dispatcherMessage, requestManager, request.ClientGuid,logger);
                var model = request.CreateRequestModel(senderName, guid, productId);

                dispatcherMessage.SecondaryBodyBytes = model.ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";

                await AddTransactionAsync(requestManager, dispatcherMessage, request, guid, token, senderName, productId);
                dispatcherMessage.SetExtraValue("ClientGuid", request.ClientGuid);
            }
            catch (MediatorException) { throw; }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var model = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                if (model.Error == "Forbidden")
                {
                    await ClearDependentCacheAndMoveBackward(cacheService, requestManager, dispatcherMessage);
                    return;
                }

                var message = await requestManager.GetThirdPartyResultMessages("BillCharge", model.RsCode);

                var transactionId = CompleteTransactionModelAndGetTransactionId(dispatcherMessage, message, model);

                model.Guid = dispatcherMessage.GetExtraValue<string>("ClientGuid");
                dispatcherMessage.EndPointResponse = message.RsCode == 1 ?
                    SetSuccessfulResult(message, model, transactionId) :
                    SetUnSuccessfulResult(message.RsCode, model.Error);

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("OutflowExc", 0);
            }
        }

        #region private methods
        private void MoveToPrevMediatorToGetValidToken(IDispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.BillCharge.GetToken");
        }
        private void AddTokenToHeader(IDispatcherMessage dispatcherMessage, string token)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                dispatcherMessage.RequestHeaders.Add("Authorization", new[] { token });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { token };
        }
        private async Task<(string guid, string sender, string productId)> GetPropertiesFromConfig(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string ClientGuid,ILogger logger)
        {
            // var sender = dispatcherMessage.Client.CIFNickname;
            //var sender = dispatcherMessage.StaticValues["BillChargeSender"];
            string sender;

            if (!dispatcherMessage.StaticValues.Any(x => x.Key == "BillChargeSender"))
            {
                logger.LogWarning("BillChargeSenderNotSet.UseCIFNickName");
                sender = dispatcherMessage.Client.CIFNickname;
            }
            else
                sender = dispatcherMessage.StaticValues["BillChargeSender"];

            if (string.IsNullOrWhiteSpace(sender) || sender.Length != 6)
                throw new MediatorException("Sender is not correctly setted in client.CIFNickname", 1015);

            var options = dispatcherMessage.ApiOptions;
            return ($"{options["BillChargeUsername"]}{ClientGuid}", sender, options["CharityProductId"]);
        }
        private async Task AddTransactionAsync(IRequestManager requestManager, DispatcherMessage dispatcherMessage, RequestModel request, string guid, string token, string sender, string productId)
        {
            var getTran = await dispatcherMessage.GetTransactionIdVer02(request.TransactionId);
            if (!getTran.IsSuccess)
                throw new MediatorException("Error in generate Trx", getTran.RsCode);

            var transactionObj = new CharityTransaction
            {
                TransactionId = request.TransactionId,
                Guid = guid,
                ProductId = productId,
                Sender = sender,
                JwtToken = token,
                TraceNo = request.TraceNo,
                ReferenceNo = request.ReferenceNo,
                RequestDate = request.RequestDate,
                RequestTime = request.RequestTime,
                PAN = request.PAN,
                TerminalType = request.TerminalType,
                Amount = request.Amount,
                CompanyCode = request.CompanyCode.ToString()
            };

            dispatcherMessage.Transactions.Add(new Transaction<CharityTransaction>(request.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.CharityPayment));
        }
        private async Task ClearDependentCacheAndMoveBackward(IBackendCacheService cacheService, IRequestManager requestManager, DispatcherMessage dispatcherMessage)
        {
            await cacheService.DeleteKey("BillChargeToken:" + await requestManager.GetMediatorServiceOption("BillChargeUsername"));
            MoveToPrevMediatorToGetValidToken(dispatcherMessage);
        }
        private string CompleteTransactionModelAndGetTransactionId(IDispatcherMessage dispatcherMessage, Message message, ResponseModel model)
        {
            var lastTran = dispatcherMessage.Transactions.Last();
            lastTran.RsCode = message.RsCode;

            var tranObj = (CharityTransaction)lastTran.TransactionObject;
            tranObj.IsSuccess = message.RsCode == 1;
            tranObj.RsCode = message.RsCode;
            tranObj.ErrorCode = model.RsCode;
            tranObj.Message = model.Error;
            tranObj.ReceivedDt = model.ReceivedDt;

            return tranObj.TransactionId;
        }
        private string SetSuccessfulResult(Message message, ResponseModel model, string transactionId)
        {
            return new
            {
                IsSuccess = true,
                message.RsCode,
                Message = message.FaMessage,
                ResultData = new
                {
                    ClientGuid = model.Guid,
                    model.ReferenceNo,
                    model.TraceNo,
                    TransactionDate = model.ReceivedDt,
                    model.CompanyCode,
                    model.CompanyName,
                    model.CompanyNameEn,
                    model.PAN,
                    TransactionId = transactionId
                }
            }.ToJson();
        }
        private string SetUnSuccessfulResult(int rsCode, string message)
        {
            return new
            {
                IsSuccess = false,
                Message = message,
                RsCode = rsCode
            }.ToJson();
        }
        #endregion
    }
}

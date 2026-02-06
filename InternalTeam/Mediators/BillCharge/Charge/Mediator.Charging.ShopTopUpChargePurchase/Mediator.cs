using System;
using System.Linq;
using System.Threading.Tasks;
 
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using Serilog.Core;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Charging.ShopTopUpChargePurchase
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<Request>();

                dispatcherMessage.SetExtraValue("ClientGuid", request.ClientGuid);

                var billChargeToken = dispatcherMessage.GetExtraValue<string>("BillChargeToken");
                if (string.IsNullOrEmpty(billChargeToken))
                {
                    MoveToPrevMediatorToGetValidToken(dispatcherMessage);
                    return;
                }

                AddTokenToHeader(dispatcherMessage, billChargeToken);

                var (guid, senderName, productId) = await GetPropertiesFromConfig(dispatcherMessage, requestManager, request.ClientGuid, logger);
                var model = request.CreateRequestModel(senderName, guid, productId);

                dispatcherMessage.SecondaryBodyBytes = model.ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";

                await AddTransactionAsync(requestManager, dispatcherMessage, request, guid, billChargeToken, senderName, productId);
            }
            catch (MediatorException) { throw; }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.StatusCode == System.Net.HttpStatusCode.RequestTimeout)
                {
                    dispatcherMessage.SetExtraValue("IsTimeout", true);
                    return;
                }
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response.Error == "Forbidden")
                {
                    await ClearDependentCacheAndMoveBackward(cacheService, requestManager, dispatcherMessage);
                    return;
                }

                var clientGuid = dispatcherMessage.GetExtraValue<string>("ClientGuid");

                var message = await requestManager.GetThirdPartyResultMessages("BcpTopupCharge", response.RsCode);

                var transactionId =  CompleteTransactionModelAndGetTransactionId(dispatcherMessage, message, response);

                dispatcherMessage.EndPointResponse = message.RsCode == 1 ?
                    SetSuccessfulResult(message, response, transactionId, clientGuid) :
                    SetUnSuccessfulResult(message.RsCode, response.Error);
                 if (message.RsCode != 1) dispatcherMessage.FlowState = false;
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue($"Response-{dispatcherMessage.GetMediatorName()}".ToUpper(), dispatcherMessage.EndPointResponse);
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch(exception.Message, exception);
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

        private async Task<(string guid, string sender, string productId)> GetPropertiesFromConfig(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string clientGuid, ILogger logger)
        {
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
            return ($"{options["BillChargeUsername"]}{clientGuid}", sender, options["BillChargeProductId"]);
        }

        private async Task AddTransactionAsync(IRequestManager requestManager, DispatcherMessage dispatcherMessage, Request request, string guid, string token, string sender, string productId)
        {
            var getTran = await dispatcherMessage.GetTransactionIdVer02(request.TransactionId);
            if (!getTran.IsSuccess)
                throw new MediatorException("Error in generate Trx", getTran.RsCode);

            var transactionObj = new BcpTopUpTransaction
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
                ChargeMobileNumber = request.ChargeMobileNumber,
                MobileNumber = request.MobileNumber,
                OperatorId = request.OperatorId,
                ChargeType = request.ChargeType,
                TerminalCode = request.TerminalCode,
                TopupType = request.TopUpType
            };
            var transactionKind = TransactionKind.ShopTopUPCharge;
            if (dispatcherMessage.MediatorNamespaces.Contains("Mediator.In.Charging.ShopPurchaseWithFinancial.Request"))
            {
                transactionKind = TransactionKind.ShopTopUPCharge_inquiry;
            }
            dispatcherMessage.Transactions.Add(new Transaction<BcpTopUpTransaction>(request.TransactionId, dispatcherMessage.ClientId, transactionObj, transactionKind));
        }

        private async Task ClearDependentCacheAndMoveBackward(IBackendCacheService cacheService, IRequestManager requestManager, DispatcherMessage dispatcherMessage)
        {
            await cacheService.DeleteKey("BillChargeToken:" + await requestManager.GetMediatorServiceOption("BillChargeUsername"));
            MoveToPrevMediatorToGetValidToken(dispatcherMessage);
        }

        private string CompleteTransactionModelAndGetTransactionId(DispatcherMessage dispatcherMessage, Message message, Response model)
        {
            var lastTran = dispatcherMessage.Transactions.Last();
            lastTran.RsCode = message.RsCode;

            var tranObj = (BcpTopUpTransaction)lastTran.TransactionObject;
            tranObj.IsSuccess = message.RsCode == 1;
            tranObj.RsCode = message.RsCode;
            tranObj.ErrorCode = model.RsCode;
            tranObj.Message = model.Error;
            tranObj.ReceivedDt = model.ReceivedDt;
            
             return tranObj.TransactionId;
        }

        private string SetSuccessfulResult(Message message, Response model, string transactionId, string clientGuid)
        {
            return new
            {
                IsSuccess = true,
                message.RsCode,
                Message = message.FaMessage,
                ResultData = new
                {
                    TransactionId = transactionId,
                    ClientGuid = clientGuid,
                    TransactionDate = model.ReceivedDt,
                    model.TerminalType,
                    model.ChargeType,
                    model.Amount,
                    model.MobileNumber,
                    model.NationalCode,
                    model.PAN,
                    model.EchargeId,
                    model.TraceNo,
                    model.ReferenceNo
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

using Microsoft.Extensions.Logging;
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
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Charging.TopUpChargePurchase
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger,
            IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                CheckBadRequest(request);

                var token = dispatcherMessage.GetExtraValue<string>("BillChargeToken");
                if (string.IsNullOrEmpty(token))
                {
                    MoveBackwardInMediatorStepsToGetValidToken(dispatcherMessage);
                    return;
                }

                AddToken(dispatcherMessage, token);

                var guid = await ExtractGuId(requestManager, request, dispatcherMessage);
                var senderName = await ExtractSenderName(requestManager, dispatcherMessage);
                var model = request.AsBcpRequestModel(senderName, guid);

                dispatcherMessage.SecondaryBodyBytes = model.ToJson().ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";

                await AddTransactionAsync(dispatcherMessage, request, guid, token, senderName);
            }
            catch (MediatorException) { throw; }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger,
            IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var model = dispatcherMessage.EndPointResponse.JsonDeserialize<BcpResponse>();
                if (model.Error == "Forbidden")
                {
                    await ClearDependentCacheAndMoveBackward(cacheService, requestManager, dispatcherMessage);
                    return;
                }

                var message = await requestManager.GetThirdPartyResultMessages("BcpTopupCharge", model?.RsCode);

                if (model.RsCode == "2")
                    message.FaMessage = model.Error;

                var transactionId = CompleteTransactionModelAndGetTransactionId(dispatcherMessage, message, model);
                dispatcherMessage.ContentType = "application/json";


                if (message.RsCode == 1)
                    SetSuccessfulResult(dispatcherMessage, message, model, transactionId);
                else
                    SetUnSuccessfulResult(dispatcherMessage, message, model.Error);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("OutflowExc", 0);
            }
        }

        #region private methods
        private void MoveBackwardInMediatorStepsToGetValidToken(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.BillCharge.GetToken");
        }


        private async Task<string> ExtractGuId(IRequestManager requestManager, RequestModel request, DispatcherMessage dispatcherMessage)
        {
            var options = dispatcherMessage.ApiOptions;
            var prefix = options["BillChargeUsername"];
            return $"{prefix}{request.ClientGuid}";
        }

        private async Task<string> ExtractSenderName(IRequestManager requestManager, DispatcherMessage dispatcherMessage)
        {
            //Todo: should use StaticValue?! 
            //var sender = dispatcherMessage.StaticValues["BillChargeSender"];
            var options = dispatcherMessage.ApiOptions;
            return options["CifSender"];
        }

        private async Task AddTransactionAsync(DispatcherMessage dispatcherMessage, RequestModel request,
            string guid, string token, string sender)
        {
            var getTran = await dispatcherMessage.GetTransactionIdVer02();
            if (!getTran.IsSuccess)
                throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);

            var transactionObj = new DirectChargingTransaction
            {
                TransactionId = getTran.TransactionId,
                TraceNo = request.TraceNo,
                ReferenceNo = request.ReferenceNo,
                Guid = guid,
                ProductId = "03",
                CompanyCode = request.CompanyCode,
                Amount = request.Amount,
                PAN = request.PAN,
                BranchIndex = request.BranchIndex,
                RegionIndex = request.RegionIndex,
                RequestDate = request.RequestDate,
                RequestTime = request.RequestTime,
                TerminalType = request.TerminalType,
                ChargeType = request.ChargeType,
                NationalCode = request.NationalCode,
                MobileNumber = request.MobileNumber,
                Desc = request.Desc,
                TopUpType = request.TopUpType,
                Sender = sender,
                JwtToken = token
            };
            var transaction = new Transaction<DirectChargingTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.DirectCharge);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private async Task ClearDependentCacheAndMoveBackward(IBackendCacheService cacheService, IRequestManager requestManager, DispatcherMessage dispatcherMessage)
        {
            await cacheService.DeleteKey("BillChargeToken:" + await requestManager.GetMediatorServiceOption("BillChargeUsername"));
            MoveBackwardInMediatorStepsToGetValidToken(dispatcherMessage);
        }

        private string CompleteTransactionModelAndGetTransactionId(DispatcherMessage dispatcherMessage, Message message, BcpResponse model)
        {
            var lastTran = dispatcherMessage.Transactions.Last();
            lastTran.RsCode = message.RsCode;
            lastTran.ExtraData = model.Guid;

            var tranObj = (DirectChargingTransaction)lastTran.TransactionObject;
            tranObj.IsSuccess = message.RsCode == 1;
            lastTran.RsCode = message.RsCode;
            tranObj.RsCode = message.RsCode;
            tranObj.ErrorCode = model?.RsCode;
            tranObj.Message = model?.Error;
            tranObj.ReceivedDt = model?.ReceivedDt;

            return tranObj.TransactionId;
        }

        private void SetSuccessfulResult(DispatcherMessage dispatcherMessage, Message message, BcpResponse model, string transactionId)
        {

            dispatcherMessage.EndPointResponse = new
            {
                IsSuccess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = new ResponseModel
                {
                    PAN = model.PAN,
                    TerminalType = model.TerminalType,
                    ReferenceNo = model.ReferenceNo,
                    Amount = model.Amount,
                    ChargeType = model.ChargeType,
                    TraceNo = model.TraceNo,
                    ReceivedDt = model.ReceivedDt,
                    TransactionId = transactionId
                }
            }.ToJson();
        }

        private void SetUnSuccessfulResult(DispatcherMessage dispatcherMessage, Message message, string error)
        {

            dispatcherMessage.EndPointResponse = new
            {
                IsSuccess = false,
                Message = string.IsNullOrEmpty(error) ? message.FaMessage : error,
                RsCode = message.RsCode
            }.ToJson();
        }

        private void CheckBadRequest(RequestModel request)
        {
            if (request.TopUpType == 1 || request.TopUpType == 2)
                return;

            throw new MediatorException("InvalidRequest", 1038);
        }

        private void AddToken(DispatcherMessage dispatcherMessage, string token)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                dispatcherMessage.RequestHeaders.Add("Authorization", new[] { token });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { token };
        }

        #endregion
    }
}

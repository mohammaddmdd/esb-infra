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
using System.Threading.Tasks;

namespace Mediator.Charging.TopUpChargeReverse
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

                var guid = await ExtractGuId(dispatcherMessage, requestManager, request);
                var senderName = await ExtractSenderName(requestManager, dispatcherMessage);
                var bcpRequestModel = request.AsBcpRequestModel(senderName, guid).ToJson();

                dispatcherMessage.SecondaryBodyBytes = bcpRequestModel.ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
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
                AddTransaction(dispatcherMessage, message, model);
                dispatcherMessage.ContentType = "application/json";
                
                if (model.RsCode == "2")
                    message.FaMessage = model.Error;

                if (message.RsCode == 1)
                    SetSuccessfulResult(dispatcherMessage, message, model);
                else
                    SetUnSuccessfulResult(dispatcherMessage, message, model.Error);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex); ;
                throw new MediatorException("OutflowExc", 0);
            }

        }

        #region private methods
        private void MoveBackwardInMediatorStepsToGetValidToken(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.BillCharge.GetToken");
        }

        private async Task<string> ExtractGuId(DispatcherMessage dispatcherMessage, IRequestManager requestManager, RequestModel request)
        {
            var options = dispatcherMessage.ApiOptions;
            var prefix = options["BillChargeUsername"];
            var guid = $"{prefix}{request.ClientGuid}";
            dispatcherMessage.SetExtraValue("guid", guid);
            return guid;


        }

        private async Task<string> ExtractSenderName(IRequestManager requestManager, DispatcherMessage dispatcherMessage)
        {
            //Todo: should use StaticValue?! 
            //var sender = dispatcherMessage.StaticValues["BillChargeSender"];
            var options = dispatcherMessage.ApiOptions;
            return options["CifSender"];
        }

        private async Task ClearDependentCacheAndMoveBackward(IBackendCacheService cacheService, IRequestManager requestManager, DispatcherMessage dispatcherMessage)
        {
            await cacheService.DeleteKey("BillChargeToken:" + await requestManager.GetMediatorServiceOption("BillChargeUsername"));
            MoveBackwardInMediatorStepsToGetValidToken(dispatcherMessage);
        }

        private void AddTransaction(DispatcherMessage dispatcherMessage, Message message, BcpResponse model)
        {
            var guid = dispatcherMessage.GetExtraValue<string>("guid");

            var transactionObj = new DirectChargingTransaction
            {
                TraceNo = model.TraceNo,
                ReferenceNo = model.ReferenceNo,
                Guid = guid,
                ProductId = "03",
                ErrorCode = model?.RsCode,
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                ReceivedDt = model?.ReceivedDt,
                Message = string.IsNullOrEmpty(model.Error) ? message.FaMessage : model.Error,

            };
            var transaction = new Transaction<DirectChargingTransaction>(null, dispatcherMessage.ClientId, transactionObj, TransactionKind.DirectChargeReverse)
            {
                RsCode = message.RsCode,
                ExtraData = guid
            };
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void SetSuccessfulResult(DispatcherMessage dispatcherMessage, Message message, BcpResponse model)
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
                    TraceNo = model.TraceNo,
                    ReceivedDt = model.ReceivedDt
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
            if (request.TopupType == 1 || request.TopupType == 2)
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

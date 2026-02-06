using System;
using System.Linq;
using System.Threading.Tasks;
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

namespace Mediator.Charging.InqueryCharityPayment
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

                var (guid, senderName, productId) = await GetPropertiesFromConfig(dispatcherMessage, requestManager, request.ClientGuid, logger);
                var model = request.CreateRequestModel(senderName, guid, productId);
                dispatcherMessage.SetExtraValue("ClientGuid", request.ClientGuid);

                dispatcherMessage.SecondaryBodyBytes = model.ConvertToBytes();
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


                model.Guid = dispatcherMessage.GetExtraValue<string>("ClientGuid");
                dispatcherMessage.EndPointResponse = message.RsCode == 1 ?
                    SetSuccessfulResult(message, model) :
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
        private async Task<(string guid, string sender, string productId)> GetPropertiesFromConfig(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string ClientGuid, ILogger logger)
        {
            //var sender = dispatcherMessage.Client.CIFNickname;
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
        private async Task ClearDependentCacheAndMoveBackward(IBackendCacheService cacheService, IRequestManager requestManager, DispatcherMessage dispatcherMessage)
        {
            await cacheService.DeleteKey("BillChargeToken:" + await requestManager.GetMediatorServiceOption("BillChargeUsername"));
            MoveToPrevMediatorToGetValidToken(dispatcherMessage);
        }
        private string SetSuccessfulResult(Message message, ResponseModel model)
        {
            return new
            {
                IsSuccess = true,
                message.RsCode,
                Message = message.FaMessage,
                ResultData = new
                {
                    model.CompanyNameEn,
                    model.CompanyName,
                    model.CompanyCode,
                    ClientGuid = model.Guid,
                    TransactionDate = model.ReceivedDt,
                    model.TerminalType,
                    model.Amount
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

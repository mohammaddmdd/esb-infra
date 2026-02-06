using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Charging.GetListCharityOrganization
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                var token = dispatcherMessage.GetExtraValue<string>("BillChargeToken");
                if (string.IsNullOrEmpty(token))
                {
                    MoveToPrevMediatorToGetValidToken(dispatcherMessage);
                    return;
                }

                AddTokenToHeader(dispatcherMessage, token);

                var (guid, productId) = await GetPropertiesFromConfig(requestManager, requestModel.ClientGuid, dispatcherMessage);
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
                    throw new MediatorException("Sender is not correctly se tted in client.CIFNickname", 1015);

                dispatcherMessage.SetExtraValue("ClientGuid", requestModel.ClientGuid);

                dispatcherMessage.SecondaryBodyBytes = requestModel.CreateRequestModel(sender, guid, productId, requestModel.TerminalType);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException) { throw; }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message);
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

                var message = await requestManager.GetThirdPartyResultMessages("BillCharge", model?.RsCode);


                if (message.RsCode == 1)
                {
                    model.Guid = dispatcherMessage.GetExtraValue<string>("ClientGuid");
                    dispatcherMessage.EndPointResponse = SetSuccessResult(message, model);

                }
                else
                    dispatcherMessage.EndPointResponse = SetUnsuccessResult(model.Error, message.RsCode);

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("OutflowExc", 0);
            }

            dispatcherMessage.ContentType = "application/json";
        }


        #region privateMethods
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
        private async Task<(string guid, string productId)> GetPropertiesFromConfig(IRequestManager requestManager, string ClientGuid, DispatcherMessage dispatcherMessage)
        {
            var options = dispatcherMessage.ApiOptions;
            var prefix = options["BillChargeUsername"];
            return ($"{prefix}{ClientGuid}", options["CharityProductId"]);
        }
        private async Task ClearDependentCacheAndMoveBackward(IBackendCacheService cacheService, IRequestManager requestManager, DispatcherMessage dispatcherMessage)
        {
            await cacheService.DeleteKey("BillChargeToken:" + await requestManager.GetMediatorServiceOption("BillChargeUsername"));
            MoveToPrevMediatorToGetValidToken(dispatcherMessage);
        }

        private string SetUnsuccessResult(string errorMessage, int rsCode)
        {
            return new
            {
                IsSuccess = false,
                Message = errorMessage,
                RsCode = rsCode
            }.ToJson();
        }

        private string SetSuccessResult(Message message, ResponseModel model)
        {
            return new
            {
                IsSuccess = true,
                message.RsCode,
                Message = message.FaMessage,
                model.Guid,
                ResultData = model.Packages.JsonDeserialize<List<Company>>()
            }.ToJson();
        }

        #endregion


    }
}

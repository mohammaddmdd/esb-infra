using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Mediator.In.Hamyari.EditAmountDeskBudget.Models;
using ServiceBus.ApiGateway.Core.Business.MBSModels;
using System.Linq;

namespace Mediator.In.Hamyari.EditAmountDeskBudget
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                AddHeaderItem(dispatcherMessage, requestModel);
                dispatcherMessage.SecondaryBodyBytes = GenerateRequestBody(requestModel);
                dispatcherMessage.ContentType = "application/json-patch+json";
                dispatcherMessage.HttpMethod = HttpMethodType.Put;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message);
                throw new MediatorException(exception.Message, 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message;
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    message = await requestManager.GetResultMessageByRsCode(1);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    message = await requestManager.GetResultMessageByRsCode(1038);
                }
                else
                {
                    var failedResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedResponseModel>();
                    message = await requestManager.GetThirdPartyResultMessages("Hamyari", failedResponseModel.ErrorCode);

                    if (failedResponseModel.ModelStateErrors != null)
                    {
                        var errorList = GenerateErrorListItem(failedResponseModel.ModelStateErrors);
                        throw new MediatorException("InvalidInput", message.RsCode, errorList);
                    }
                    if (!string.IsNullOrEmpty(failedResponseModel.Message))
                        message.FaMessage = failedResponseModel.Message;
                }

                dispatcherMessage.EndPointResponse = message.RsCode == 1 ? ResultModel.Set(true, message.FaMessage, message.RsCode) : ResultModel.Set(false, message.FaMessage, message.RsCode);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region Private methods
        public ErrorItem GenerateError(int rsCode, string message, string propertyName)
        {
            return new ErrorItem
            {
                Code = rsCode,
                Desc = message,
                ParamName = propertyName,
                ParamPath = propertyName,
            };
        }

        public List<ErrorItem> GenerateErrorListItem(ModelStateErrors modelStateErrors)
        {
            var errorListItem = new List<ErrorItem>();
            if (modelStateErrors.Amount != null && modelStateErrors.Amount.Any())
                foreach (var errorItem in modelStateErrors.Amount)
                    errorListItem.Add(GenerateError(1038, errorItem, "Amount"));

            if (modelStateErrors.BankerCode != null && modelStateErrors.BankerCode.Any())
                foreach (var errorItem in modelStateErrors.BankerCode)
                    errorListItem.Add(GenerateError(1038, errorItem, "BankerCode"));

            if (modelStateErrors.Description != null && modelStateErrors.Description.Any())
                foreach (var errorItem in modelStateErrors.Description)
                    errorListItem.Add(GenerateError(1038, errorItem, "Description"));

            if (modelStateErrors.DeskBudgetId != null && modelStateErrors.DeskBudgetId.Any())
                foreach (var errorItem in modelStateErrors.DeskBudgetId)
                    errorListItem.Add(GenerateError(1038, errorItem, "DeskBudgetId"));

            if (modelStateErrors.ExpireDate != null && modelStateErrors.ExpireDate.Any())
                foreach (var errorItem in modelStateErrors.ExpireDate)
                    errorListItem.Add(GenerateError(1038, errorItem, "ExpireDate"));

            if (modelStateErrors.ExpireTime != null && modelStateErrors.ExpireTime.Any())
                foreach (var errorItem in modelStateErrors.ExpireTime)
                    errorListItem.Add(GenerateError(1038, errorItem, "ExpireTime"));

            if (modelStateErrors.RowVersion != null && modelStateErrors.RowVersion.Any())
                foreach (var errorItem in modelStateErrors.RowVersion)
                    errorListItem.Add(GenerateError(1038, errorItem, "RowVersion"));

            return errorListItem;
        }

        private static void AddHeaderItem(DispatcherMessage dispatcherMessage, RequestModel requestModel)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("BankerCode"))
                dispatcherMessage.RequestHeaders.Add("BankerCode", new string[] { requestModel.BankerCode });
            else
                dispatcherMessage.RequestHeaders["BankerCode"] = new[] { requestModel.BankerCode };
        }
        private byte[] GenerateRequestBody(RequestModel requestModel)
        {

            return new HamyariRequestModel

            {
                ExpireDate = requestModel.ExpireDate,
                ExpireTime = requestModel.ExpireTime,
                Description = requestModel.Description,
                DeskBudgetId = requestModel.DeskBudgetId,
                RowVersion = requestModel.RowVersion,
                Amount = requestModel.Amount
            }.ToJson().ConvertToBytes();


        }
        #endregion
    }
}

using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.In.Hamyari.DefinitionDeskBudget.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Hamyari.DefinitionDeskBudget
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                AddHeader(dispatcherMessage, requestModel);
                dispatcherMessage.SecondaryBodyBytes = GenerateRequestBody(requestModel);
                dispatcherMessage.ContentType = "application/json-patch+json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var successfulResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessfulResponseModel>();
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(true, message.FaMessage, message.RsCode, successfulResponseModel);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode);
                }
                else
                {
                    var failedResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<FailedResponseModel>();
                    var message = await requestManager.GetThirdPartyResultMessages("Hamyari", failedResponseModel.ErrorCode);

                    if (failedResponseModel.ModelStateErrors != null)
                    {
                        var errorList = GenerateErrorListItem(failedResponseModel.ModelStateErrors);
                        throw new MediatorException("InvalidInput", message.RsCode, errorList);
                    }

                    if (!string.IsNullOrEmpty(failedResponseModel.Message))
                        message.FaMessage = failedResponseModel.Message;

                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode);
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("OutFlowException", 0);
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

            if (modelStateErrors.DeskCode != null && modelStateErrors.DeskCode.Any())
                foreach (var errorItem in modelStateErrors.DeskCode)
                    errorListItem.Add(GenerateError(1038, errorItem, "DeskCode"));

            if (modelStateErrors.ExpireDate != null && modelStateErrors.ExpireDate.Any())
                foreach (var errorItem in modelStateErrors.ExpireDate)
                    errorListItem.Add(GenerateError(1038, errorItem, "ExpireDate"));

            if (modelStateErrors.ExpireTime != null && modelStateErrors.ExpireTime.Any())
                foreach (var errorItem in modelStateErrors.ExpireTime)
                    errorListItem.Add(GenerateError(1038, errorItem, "ExpireTime"));

            if (modelStateErrors.LoanTypeCode != null && modelStateErrors.LoanTypeCode.Any())
                foreach (var errorItem in modelStateErrors.LoanTypeCode)
                    errorListItem.Add(GenerateError(1038, errorItem, "LoanTypeCode"));

            return errorListItem;
        }


        private static void AddHeader(IDispatcherMessage dispatcherMessage, RequestModel requestModel)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("BankerCode"))
                dispatcherMessage.RequestHeaders.Add("BankerCode", new[] { requestModel.BankerCode });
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
                DeskCode = requestModel.DeskCode,
                LoanTypeCode = requestModel.LoanTypeCode,
                Amount = requestModel.Amount
            }.ToJson().ConvertToBytes();
        }

        #endregion
    }
}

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
using Mediator.In.Hamyari.DeskBudgetInfoReports.Models;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Mediator.In.Hamyari.DeskBudgetInfoReports
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                ValidateRequest(requestModel);
                AddHeaderItem(dispatcherMessage, requestModel.BankerCode);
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
                throw new MediatorException(exception.Message, 0);
            }
        }


        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                Message message = new Message();
                List<ResponseSuccessModel> responseModel = new List<ResponseSuccessModel>();
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<List<ResponseSuccessModel>>();
                    message = await requestManager.GetResultMessageByRsCode(1);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    message = await requestManager.GetResultMessageByRsCode(1038);
                }
                else
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseErrorModel>();
                    message = await requestManager.GetThirdPartyResultMessages("Hamyari", response.ErrorCode);
                    if (response.ModelStateErrors != null)
                    {
                        var errorList = GenerateErrorListItem(response.ModelStateErrors);
                        throw new MediatorException("InvalidInput", message.RsCode, errorList);
                    }

                    if (!string.IsNullOrEmpty(response.Message))
                        message.FaMessage = response.Message;
                }

                dispatcherMessage.EndPointResponse = message.RsCode == 1 ? ResultModel.Set(true, message.FaMessage, message.RsCode, responseModel) : ResultModel.Set(false, message.FaMessage, message.RsCode);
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
            if (modelStateErrors.CreationDateFrom != null && modelStateErrors.CreationDateFrom.Any())
                foreach (var errorItem in modelStateErrors.CreationDateFrom)
                    errorListItem.Add(GenerateError(1038, errorItem, "CreationDateFrom"));

            if (modelStateErrors.BankerCode != null && modelStateErrors.BankerCode.Any())
                foreach (var errorItem in modelStateErrors.BankerCode)
                    errorListItem.Add(GenerateError(1038, errorItem, "BankerCode"));

            if (modelStateErrors.CreationDateTo != null && modelStateErrors.CreationDateTo.Any())
                foreach (var errorItem in modelStateErrors.CreationDateTo)
                    errorListItem.Add(GenerateError(1038, errorItem, "CreationDateTo"));

            if (modelStateErrors.DeskCode != null && modelStateErrors.DeskCode.Any())
                foreach (var errorItem in modelStateErrors.DeskCode)
                    errorListItem.Add(GenerateError(1038, errorItem, "DeskCode"));

            if (modelStateErrors.DeskBudgetId != null && modelStateErrors.DeskBudgetId.Any())
                foreach (var errorItem in modelStateErrors.DeskBudgetId)
                    errorListItem.Add(GenerateError(1038, errorItem, "DeskBudgetId"));

            if (modelStateErrors.ExpireDateFrom != null && modelStateErrors.ExpireDateFrom.Any())
                foreach (var errorItem in modelStateErrors.ExpireDateFrom)
                    errorListItem.Add(GenerateError(1038, errorItem, "ExpireDateFrom"));

            if (modelStateErrors.LoanTypeCode != null && modelStateErrors.LoanTypeCode.Any())
                foreach (var errorItem in modelStateErrors.LoanTypeCode)
                    errorListItem.Add(GenerateError(1038, errorItem, "LoanTypeCode"));

            if (modelStateErrors.ExpireDateTo != null && modelStateErrors.ExpireDateTo.Any())
                foreach (var errorItem in modelStateErrors.ExpireDateTo)
                    errorListItem.Add(GenerateError(1038, errorItem, "ExpireDateTo"));

            if (modelStateErrors.PageNumber != null && modelStateErrors.PageNumber.Any())
                foreach (var errorItem in modelStateErrors.PageNumber)
                    errorListItem.Add(GenerateError(1038, errorItem, "PageNumber"));

            if (modelStateErrors.PageSize != null && modelStateErrors.PageSize.Any())
                foreach (var errorItem in modelStateErrors.PageSize)
                    errorListItem.Add(GenerateError(1038, errorItem, "PageSize"));

            return errorListItem;
        }


        private void ValidateRequest(RequestModel requestItem)
        {
            CheckDateFormat("ExpireDateFrom", requestItem.ExpireDateFrom);
            CheckDateFormat("ExpireDateTo", requestItem.ExpireDateTo);
            CheckDateFormat("CreationDateFrom", requestItem.CreationDateFrom);
            CheckDateFormat("CreationDateTo", requestItem.CreationDateTo);
        }

        private void CheckDateFormat(string dateName, string DateValue)
        {
            if (!string.IsNullOrEmpty(DateValue)
             && (!DateTime.TryParseExact(DateValue, "yyyy/MM/dd", new CultureInfo("fa-IR"), DateTimeStyles.None, out var _)
             || !DateValue.IsPersianDateValid()))
                throw new MediatorException("Invalid Date", 1038,
                     new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = string.Format("{0}", dateName) } });
        }
        private static void AddHeaderItem(DispatcherMessage dispatcherMessage, string bankerCode)
        {

            if (!dispatcherMessage.RequestHeaders.ContainsKey("BankerCode"))
                dispatcherMessage.RequestHeaders.Add("BankerCode", new string[] { bankerCode });
            else
                dispatcherMessage.RequestHeaders["BankerCode"] = new[] { bankerCode };
        }

        private byte[] GenerateRequestBody(RequestModel requestModel)
        {
            return new HamyaryRequestModel()
            {
                DeskBudgetId = requestModel.DeskBudgetId,
                LoanTypeCode = requestModel.LoanTypeCode,
                ExpireDateFrom = requestModel.ExpireDateFrom,
                ExpireDateTo = requestModel.ExpireDateTo,
                CreationDateFrom = requestModel.CreationDateFrom,
                CreationDateTo = requestModel.CreationDateTo,
                DeskCode = requestModel.DeskCode,
                PageNumber = requestModel.PageNumber,
                PageSize = requestModel.PageSize,
            }.ToJson().ConvertToBytes();
        }
        #endregion
    }
}

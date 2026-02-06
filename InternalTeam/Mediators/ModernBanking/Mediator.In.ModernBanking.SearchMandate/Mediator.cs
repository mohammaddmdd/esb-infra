using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Mediator.In.ModernBanking.SearchMandate.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

 

namespace Mediator.In.ModernBanking.SearchMandate
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                ValidateToken(dispatcherMessage);
                dispatcherMessage.SecondaryBodyBytes = GenerateRequestBody(requestModel);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic serializeResult = null;
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK  )
                {
                    
                        serializeResult = dispatcherMessage.EndPointResponse.JsonDeserialize<List<ResponseModel>>();
                        var resultModel = serializeResult as List<ResponseModel>;
                    if (resultModel != null && resultModel.Any())
                        {
                            var message = await requestManager.GetResultMessageByRsCode(1);
                            dispatcherMessage.EndPointResponse = ResultModel.Set(true, message.FaMessage, message.RsCode, resultModel);
                        }
                        else
                        {
                            var message = await requestManager.GetResultMessageByRsCode(1122);
                            dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode);
                        }
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1711);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.BadRequest)
                {
                      serializeResult = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponseModel>();
                    var errorModel = serializeResult as ErrorResponseModel;
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode, null, errorModel);
                }
                else
                {
                    serializeResult = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponseModel>();
                    var errorModel = serializeResult as ErrorResponseModel;
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, errorModel.Title, 0);
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region Private Methods

        private byte[] GenerateRequestBody(RequestModel requestModel)
        {
            CreateDateRangeInputModel createDateRangeInputModel = new CreateDateRangeInputModel();
            var RequestBody = new Dictionary<string, object>
                {
                   { "pageNumber",int.Parse(requestModel.PageNumber)},
                   { "pageSize",int.Parse(requestModel.PageSize)},
                };

            if (!string.IsNullOrWhiteSpace(requestModel.UniqueNumber))
                RequestBody.Add("uniqueNumber", long.Parse(requestModel.UniqueNumber));

            if (!string.IsNullOrWhiteSpace(requestModel.RecordStatus))
                RequestBody.Add("recordStatus", int.Parse(requestModel.RecordStatus));

            if (!string.IsNullOrWhiteSpace(requestModel.CampaignUniqueNumber))
                RequestBody.Add("campaignUniqueNumber", long.Parse(requestModel.CampaignUniqueNumber));

            if (!string.IsNullOrWhiteSpace(requestModel.OrganizationRelationUniqueNumber))
                RequestBody.Add("organizationRelationUniqueNumber", long.Parse(requestModel.OrganizationRelationUniqueNumber));

            if (!string.IsNullOrWhiteSpace(requestModel.ParentOrganizationUniqueNumber))
                RequestBody.Add("parentOrganizationUniqueNumber", long.Parse(requestModel.ParentOrganizationUniqueNumber));

            if (!string.IsNullOrWhiteSpace(requestModel.ChildOrganizationUniqueNumber))
                RequestBody.Add("childOrganizationUniqueNumber", long.Parse(requestModel.ChildOrganizationUniqueNumber));
           
            if (!string.IsNullOrWhiteSpace(requestModel.NationalCode))
                RequestBody.Add("customerIdentificationNumber", requestModel.NationalCode);

            if (!string.IsNullOrWhiteSpace(requestModel.CustomerNumber))
                RequestBody.Add("customerNumber", requestModel.CustomerNumber);

            if (!string.IsNullOrWhiteSpace(requestModel.DepositNumber))
                RequestBody.Add("depositNumber", requestModel.DepositNumber);

            if (!string.IsNullOrWhiteSpace(requestModel.ClientRequestId))
                RequestBody.Add("clientRequestId", requestModel.ClientRequestId);

            if (!string.IsNullOrWhiteSpace(requestModel.FromDate))

                createDateRangeInputModel.dateTimeFrom = requestModel.FromDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd hh:mm:ss", "yyyy-MM-ddTHH:mm:ssZ");

            if (!string.IsNullOrWhiteSpace(requestModel.ToDate))
                createDateRangeInputModel.dateTimeTo = requestModel.ToDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd hh:mm:ss", "yyyy-MM-ddTHH:mm:ssZ");

            if (!string.IsNullOrEmpty(createDateRangeInputModel.dateTimeFrom) || !string.IsNullOrEmpty(createDateRangeInputModel.dateTimeTo))
                RequestBody.Add("createDateRangeInputModel", createDateRangeInputModel);


            return RequestBody.ToJson().ConvertToBytes();

        }

        private void ValidateToken(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("AccessToken"))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "AccessToken", ParamPath = "Header" } });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { dispatcherMessage.RequestHeaders["AccessToken"].GetValue(0).ToString() };
        }

       

        #endregion
    }
}
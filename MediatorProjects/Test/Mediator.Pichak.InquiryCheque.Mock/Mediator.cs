using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Linq;

namespace Mediator.Pichak.InquiryCheque.Mock
{
    class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var customer = ExtractCustomerModel(dispatcherMessage);
                var requestModel = ExtractInquiryCheck(dispatcherMessage);
                dispatcherMessage.SecondaryBodyBytes = PichakRequestModel.Set(requestModel, customer).ToJson().ConvertToBytes();
                var auth = $"{SystemSettings.RequestManagerOptions.MediatorOptions["PichakUserName"]}:{SystemSettings.RequestManagerOptions.MediatorOptions["PichakPassword"]}";
                if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                    dispatcherMessage.RequestHeaders.Add("Authorization", new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" });
                else
                    dispatcherMessage.RequestHeaders["Authorization"] = new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" };


                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.EndPointResponse = await GetSuccessResponse(requestManager, dispatcherMessage, requestModel); 

                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private RequestModel ExtractInquiryCheck(DispatcherMessage dispatcherMessage)
        {
            var requestModel = dispatcherMessage.GetExtraValue<string>("InquiryChequeRequest").JsonDeserialize<RequestModel>();
            if (requestModel == null)
                throw new MediatorException("InvalidinquiryCheque", 0);

            return requestModel;
        }

        private CustomerModel ExtractCustomerModel(DispatcherMessage dispatcherMessage)
        {
            var customerDetail = dispatcherMessage.GetExtraValue<string>("CustomerDetails").JsonDeserialize<CustomerModel>();
            if (!customerDetail?.IsSuccess ?? true)
                throw new MediatorException("InvalidCustomer", 0);

            return customerDetail;
        }

        private async Task<string> GetSuccessResponse(IRequestManager requestManager, DispatcherMessage dispatcherMessage, RequestModel requestModel)
        {
            var message = await requestManager.GetResultMessageByRsCode(1);
            var responseModel = @"{
    ""sayadId"": ""8987990000010740"",
    ""branchCode"": ""5702026"",
    ""bankCode"": ""57"",
    ""amount"": 100,
    ""dueDate"": ""13990905"",
    ""description"": ""تست ماک استعلام"",
    ""serialNo"": ""1230060"",
    ""fromIban"": ""IR350570020202000044113001"",
    ""currency"": 1,
    ""chequeStatus"": 1,
    ""chequeType"": 1,
    ""chequeMedia"": 1,
    ""blockStatus"": 0,
    ""guaranteeStatus"": 1,
    ""locked"": 0,
    ""chequeOwners"": [
        {
            ""idCode"": ""0011146125"",
            ""idType"": 1,
            ""name"": ""شخص ماک شده""}]
        }".JsonDeserialize<PichackResponseModel>();
            var traceId ="1234500";
            return new
            {
                IsSuccess = true,
                Rscode = message.RsCode,
                Message = message.FaMessage,
                BankCode = requestModel.BankCode,
                SayadId = requestModel.SayadId,
                Result = BuildResult(responseModel, traceId)
            }.ToJson();
        }

        private Result BuildResult(PichackResponseModel responseModel, string traceId)
        {
            return new Result
            {
                Amount = responseModel.amount.ToSafeLong(),
                BankCode = responseModel.bankCode,
                BlockStatus = responseModel.blockStatus,
                BranchCode = responseModel.branchCode,
                ChequeMedia = responseModel.chequeMedia,
                ChequeStatus = responseModel.chequeStatus,
                ChequeType = responseModel.chequeType,
                Currency = responseModel.currency,
                Description = responseModel.description,
                DueDate = responseModel.dueDate,
                FromIban = responseModel.fromIban,
                GuaranteeStatus = responseModel.guaranteeStatus,
                Locked = responseModel.locked,
                SerialNo = responseModel.serialNo,
                SeriesNo = responseModel.seriesNo,
                RequestTraceId = traceId,
                Holders = responseModel.holders
            };
        }

    }
}

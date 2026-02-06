using Mediator.In.Core.GetIbanDetails.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.GetIbanDetails
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                var issueResponse = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.CORE.ISSUEDOCUMENT");
                var issueDoc = issueResponse.JsonDeserialize<IssueResponseModel>();


                if (!issueDoc.IsSuccess)
                {
                    dispatcherMessage.IsPreMediationStep = true;
                    return;
                }
                if (request.IsOutgoingRequest.ToSafeBool())
                {
                    dispatcherMessage.IsPreMediationStep = true;
                    return;
                }
                dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.Create(request).ConvertToBytes();
                dispatcherMessage.RequestHeaders.TryAdd("UseCache", new string[] { "1" });
            }
            catch (Exception ex)
            {

                logger.LogError(ex, "InflowUnHandledExc");
                throw new MediatorException("InflowUnHandledExc", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var customerResponse = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                var issueResponse = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.CORE.ISSUEDOCUMENT");
                var issueDoc = issueResponse.JsonDeserialize<IssueResponseModel>();



                if (customerResponse != null && customerResponse.IsSuccess && customerResponse.ResultData != null)
                {
                    dispatcherMessage.EndPointResponse = new ResultModel
                    {
                        IsSuccess = issueDoc.IsSuccess,
                        RsCode = issueDoc.RsCode,
                        Message = issueDoc.Message,
                        DocumentNumber = issueDoc.DocumentNumber,
                        TransactionCode = issueDoc.TransactionCode,
                        Transactiondate = issueDoc.Transactiondate,
                        TransactionId = issueDoc.TransactionId,
                        ResultData = new ResModel
                        {
                            BranchCode = customerResponse.ResultData.BranchCode,
                            BranchName = customerResponse.ResultData.BranchName,
                            DepositNumber = customerResponse.ResultData.DepositNumber,
                            DepositTitle = customerResponse.ResultData.DepositTitle,
                            DepositTypeTitle = customerResponse.ResultData.DepositTypeTitle,
                            MainCustomerNumber = customerResponse.ResultData.MainCustomerNumber,
                        }
                    }.ToSafeJson();
                }


                dispatcherMessage.ContentType = "application/json";

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "OutflowUnHandledExc");
                throw new MediatorException("OutflowUnHandledExc", 0);
            }
        }
    }
}

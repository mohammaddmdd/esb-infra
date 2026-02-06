using Azure.Core;
using Mediator.In.BTM.AsyncRequestReport.Models;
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

namespace Mediator.In.BTM.AsyncRequestReport
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var asyncTrackerId = dispatcherMessage.GetExtraValue<string>("AsyncTrackerId");
                if (string.IsNullOrEmpty(asyncTrackerId))
                {
                    //asyncTrackerId = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>().trackerId;
                    dispatcherMessage.SetExtraValue("IsPureRequest", true);
                }
                else
                    dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.Create(asyncTrackerId);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }


        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                if (dispatcherMessage.GetExtraValue<bool>("IsPureRequest"))
                {
                    if (responseModel.ResultData?.RsCode == 2328)
                    {
                        var inprogressMsg = await requestManager.GetResultMessageByRsCode(2328);
                        foreach (var item in responseModel.ResultData.ResultData)
                        {
                            if (item.RsCode != 1)
                            {
                                item.RsCode = inprogressMsg.RsCode;
                                item.Message = inprogressMsg.FaMessage;
                            }
                        }
                        dispatcherMessage.EndPointResponse = responseModel.ToJson();
                    }
                    dispatcherMessage.FlowState = false;
                    return;
                }

                if (responseModel == null || !responseModel.IsSuccess)
                {
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.InquiaryFinalTrxStatus.End");
                    dispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.IN.CORE.GETTRANSACTIONINFORMATION", dispatcherMessage.EndPointResponse);
                    return;
                }

                var settleType = string.Empty;
                if (dispatcherMessage.ResponseHeaders.AnyNotNull() && dispatcherMessage.ResponseHeaders.ContainsKey("SettleType"))
                {
                    var originalSettleType = dispatcherMessage.ResponseHeaders.FirstOrDefault(x => x.Key == "SettleType");
                    switch (originalSettleType.Value.FirstOrDefault())
                    {
                        case "SETTLEMENT_TOOL_SATNA":
                            settleType = "Satna";
                            break;
                        case "SETTLEMENT_TOOL_PAYA":
                            settleType = "Paya";
                            break;
                        case "SETTLEMENT_TOOL_DEPOSIT":
                            settleType = "IssueDocument";
                            break;
                        default:

                            break;
                    }

                }
                bool allIsPod = false;
                var inputRequestJson = dispatcherMessage.BodyBytes.ConvertToString().Replace("FromDate", "FromTransactionDate").Replace("ToDate", "ToTransactionDate");
                var inputModel = inputRequestJson.JsonDeserialize<InputRequestModel>();
               

                var transactionKind = string.Empty;
                var transactionKindstepList = responseModel?.ResultData?.ResultData?.Select(x => x.TransactionKindStep);
                if (transactionKindstepList.AnyNotNull())
                {
                    if (transactionKindstepList.Any(x => x == "Paya"))
                        transactionKind = "BatchPaya";

                    if (!string.IsNullOrEmpty(settleType) && settleType == "Paya")
                    {
                        if (!transactionKindstepList.Any(x => x == "Paya"))
                            allIsPod = true;
                        transactionKind = "BatchPaya";
                    }

                    if (transactionKindstepList.Any(x => x == "Satna"))
                        transactionKind = "BatchSatna";

                    if (!string.IsNullOrEmpty(settleType) && settleType == "Satna")
                    {
                        if (!transactionKindstepList.Any(x => x == "Satna"))
                            allIsPod = true;
                        transactionKind = "BatchSatna";
                    }

                    if (responseModel.ResultData.ResultData.All(x => x.TransactionKindStep == "IssueDocument")
                        || responseModel.ResultData.ResultData.Any(x => x.TransactionKindStep == "IssueDocument" && x.IsSuccess))
                    {
                        transactionKind = "BatchIssueDocument";
                        
                        if (responseModel.ResultData.ResultData.All(x => x.TransactionKindStep == "IssueDocument"))
                            allIsPod = false;
                         
                    }
                    else if (transactionKindstepList.Any(x => x == "IssueDocument") || (!string.IsNullOrEmpty(settleType) && settleType == "IssueDocument"))
                    {
                        transactionKind = "BatchIssueDocument";
                        if (!transactionKindstepList.Any(x => x == "IssueDocument"))
                            allIsPod = true;
                    }

                    var hasBankName = dispatcherMessage.ApiOptions.TryGetValue("BankName", out var bankName);

                    if (responseModel?.ResultData?.RsCode == 1 ||
                        (responseModel?.ResultData?.RsCode ==2328 && hasBankName && !string.IsNullOrEmpty(bankName) && bankName.ToLower()== "tourism"))
                    {
                        var mediatorName = dispatcherMessage.GetMediatorName();
                        dispatcherMessage.SetExtraValue($"RESPONSE-{mediatorName}", responseModel.ToJson());

                        if (!string.IsNullOrEmpty(settleType))
                            dispatcherMessage.SetExtraValue("ServiceCallName", settleType);
                        else
                        {
                            switch (transactionKind)
                            {
                                case "BatchPaya":
                                    dispatcherMessage.SetExtraValue("ServiceCallName", "Paya");
                                    break;
                                case "BatchSatna":
                                    dispatcherMessage.SetExtraValue("ServiceCallName", "Satna");
                                    break;
                                case "BatchIssueDocument":
                                    dispatcherMessage.SetExtraValue("ServiceCallName", "IssueDocument");
                                    break;

                                default:
                                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.InquiaryFinalTrxStatus.End");
                                    break;
                            }
                        }
                        if (allIsPod)
                            inputModel.AsyncTrackerId = null;

                        if (!string.IsNullOrEmpty(settleType))
                        {
                            var trxIds = new List<string>();
                            foreach (var item in responseModel?.ResultData?.ResultData?.Where(x => x.TransactionKindStep == "CompleteSettlement" && x.IsSuccess).ToList())
                            {
                                trxIds.Add($"'{item.TransactionId}'");
                            }

                            inputModel.PodTransactionIdList = trxIds;

                        }
                        inputModel.MetaData = responseModel.ToJson();
                        dispatcherMessage.BodyBytes = inputModel.ToSafeJson().ConvertToBytes();
                        if (string.IsNullOrEmpty(transactionKind) && !string.IsNullOrEmpty(transactionKindstepList.FirstOrDefault())) transactionKind = "Batch" + transactionKindstepList.FirstOrDefault();
                        dispatcherMessage.SetExtraValue("TransactionKind", transactionKind);

                        if(responseModel?.ResultData?.RsCode == 2328)
                            dispatcherMessage.SetExtraValue("TransactionStatus", TransactionState.InProgress);
                        else
                            dispatcherMessage.SetExtraValue("TransactionStatus", TransactionState.Success);


                    }
                    else
                    {
                        Message message;
                        if (responseModel?.RsCode == 1108)
                        {
                            message = await requestManager.GetResultMessageByRsCode(1108);
                        }
                        else
                        {
                            message = await requestManager.GetResultMessageByRsCode(1);
                        }
                        if (string.IsNullOrEmpty(transactionKind) && !string.IsNullOrEmpty(transactionKindstepList.FirstOrDefault())) transactionKind = "Batch" + transactionKindstepList.FirstOrDefault();
                         
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, transactionKind);
                        dispatcherMessage.FlowState = false;
                    }
                }
                else
                {
                    Message message;
                    message = await requestManager.GetResultMessageByRsCode(1108);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    dispatcherMessage.FlowState = false;
                }

            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }

 
}

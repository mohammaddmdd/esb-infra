using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Core.GetPayaTransferList
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var payaInquiryRequest = dispatcherMessage.GetExtraValue<string>("PayaInquiryRequest");
                var isShaparakRequest = dispatcherMessage.GetExtraValue<bool>("IsShaparakRequest");

                if (isShaparakRequest && string.IsNullOrEmpty(payaInquiryRequest))
                {
                    dispatcherMessage.IsPreMediationStep = true;
                    return;
                }
                var requestModel = !string.IsNullOrEmpty(payaInquiryRequest) ?
                                 payaInquiryRequest.JsonDeserialize<RequestModel>() :
                                  dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                if (!ValidateDatetime(requestModel))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        Message = message.FaMessage
                    }.ToJson();

                    return;
                }

                requestModel.FirstResult = requestModel.FirstResult ?? 0;

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var userName = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var passWord = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                dispatcherMessage.UrlEncodeParams = new List<KeyValuePair<string, string>>
            {
                   new KeyValuePair<string, string>("username", userName),
                   new KeyValuePair<string, string>( "password", passWord),
                   new KeyValuePair<string, string>("endNew", requestModel.TransactionNumber),
                   new KeyValuePair<string, string>("fromDate", requestModel.FromDate),
                   new KeyValuePair<string, string>("toDate", requestModel.ToDate),
                   new KeyValuePair<string, string>("status", requestModel.Status ?? ""),
                   new KeyValuePair<string, string>("amountFrom", requestModel.AmountFrom.ToSafeString()),
                   new KeyValuePair<string, string>("amountTo", requestModel.AmountTo.ToSafeString()),
                   new KeyValuePair<string, string>("branchCode", currentBranch),
                   new KeyValuePair<string, string>("ACHCT", "SEARCH"),
                   new KeyValuePair<string, string>("depositNumber", requestModel.DepositNumber),
                   new KeyValuePair<string, string>("firstIndex", requestModel.FirstResult == null? "0": requestModel.FirstResult.ToString()),
                   new KeyValuePair<string, string>("maxCount", requestModel.MaxResult.ToString()),
                   new KeyValuePair<string, string>("accsheb", requestModel.DestinationIban)
                };

                if (!string.IsNullOrWhiteSpace(requestModel.FileUniqueIdentifier))
                    dispatcherMessage.UrlEncodeParams.Add(new KeyValuePair<string, string>("fileUniqueIdentifier", requestModel.FileUniqueIdentifier));

                if (!string.IsNullOrEmpty(requestModel.DestinationFullName))
                    dispatcherMessage.UrlEncodeParams.Add(new KeyValuePair<string, string>("accFullName", requestModel.DestinationFullName));

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (!dispatcherMessage.IsSuccessStatusCode)
                {
                    dispatcherMessage.SetExtraValue("PayaTransferListResponse", "");
                    return;
                }

                var endPointResponse = dispatcherMessage.EndPointResponse;
                var responseModel = await endPointResponse.XmlDeserialize<List>();
                Message message;
                if (responseModel.OrderPack.Any())
                {
                    message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = true,
                        message.RsCode,
                        Message = message.FaMessage,
                        ResultData = responseModel.OrderPack.Select(x => new
                        {
                            TransactionNumber = x.EndNew,
                            TransactionDate = x.Datetime.Split('-')[0],
                            TransactionTime = x.Datetime.Split('-')[1],
                            x.Amount,
                            BankName = x.Bank,
                            x.State,
                            x.BranchId,
                            x.SrcIban,
                            x.SrcDepositNumber,
                            x.Sheb,
                            x.SrcComment,
                            x.Accname,
                            x.NewFormatState
                        })
                    }.ToJson();
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode(1122);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        Message = message.FaMessage,
                        ResultData = responseModel.OrderPack
                    }.ToJson();
                }
                dispatcherMessage.SetExtraValue("PayaTransferListResponse", dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                if (!dispatcherMessage.GetExtraValue<bool>("IsShaparakRequest"))
                    throw new MediatorException(ex.Message, 0);
            }
        }

        private bool ValidateDatetime(RequestModel requestModel)
        {
            if (!string.IsNullOrEmpty(requestModel.FromDate) && !requestModel.FromDate.IsPersianDateValid(out _))
                return false;
            if (!string.IsNullOrEmpty(requestModel.ToDate) && !requestModel.ToDate.IsPersianDateValid(out _))
                return false;

            return true;
        }
    }
}

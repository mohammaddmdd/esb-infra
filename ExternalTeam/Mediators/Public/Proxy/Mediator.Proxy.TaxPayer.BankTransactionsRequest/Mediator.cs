using ResultData = Mediator.Proxy.TaxPayer.BankTransactionsRequest.Models.SubModels.ResultData;
using Mediator.Proxy.TaxPayer.BankTransactionsRequest.Models.SubModels;
using Mediator.Proxy.TaxPayer.BankTransactionsRequest.Models;
using Mediator.Proxy.TaxPayer.BankTransactionsRequest.Shared;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

//ESBEX-2927
namespace Mediator.Proxy.TaxPayer.BankTransactionsRequest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var invalidRootData = ValidateInputRequestRoot(logger, inputRequest);
                if (invalidRootData?.Dsc != null)
                {
                    dispatcherMessage.SetExtraValue(MediatorConst.InvalidPackageData, invalidRootData.ToSafeJson());
                    dispatcherMessage.IsPreMediationStep = true;
                    dispatcherMessage.MediatorIndex = 1;
                }
                else
                {
                    var validateDetails = ValidateInputRequestDetail(inputRequest);

                    List<ResultDetails> invalidNidData = validateDetails.Where(x => x.Dsc.Count > 0).Select(x => x).ToList();

                    List<DataInputRequest> validNidData = inputRequest.Data.Where(x => !invalidNidData.Any(y => y.Id == x.Id && x.Nid == y.Nid && x.Fr == y.Fr && x.To == y.To)).ToList();

                    logger.LogInformation($"InvalidNidData Count:{(invalidNidData.Any() ? invalidNidData.Count : 0)} , ValidNidData Count : {(validNidData.Any() ? validNidData.Count : 0)}");

                    dispatcherMessage.SetExtraValue(MediatorConst.InvalidNidData, invalidNidData.ToSafeJson());

                    dispatcherMessage.SetExtraValue(MediatorConst.ValidNidData, validNidData.OrderBy(x => x.Id).ToSafeJson());

                    if (!validNidData.Any())
                    {
                        Message message;
                        ResultData resultData;
                        List<ResultData> resultDataList = new();
                        if (invalidNidData != null && invalidNidData.Any())
                            foreach (var item in invalidNidData)
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.WrongInputParameters);
                                resultData = ResultData.Set(item, message);
                                resultDataList.Add(resultData);
                            }
                        dispatcherMessage.SetExtraValue(MediatorConst.NationalCodesResult, Result.Set(inputRequest, resultDataList).ToSafeJson());

                        dispatcherMessage.IsPreMediationStep = true;
                        return;
                    }
                    else
                    {
                        var outputRequestList = new List<OutputRequest>();
                        foreach (var item in validNidData)
                            outputRequestList.Add(OutputRequest.Create(item));

                        dispatcherMessage.SecondaryBodyBytes = outputRequestList.ToSafeJson().ConvertToBytes();
                    }
                }

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("EndPointResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("SearchRealCustomerByNidResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                logger.LogInformation($"SearchRealCustomerByNidResponse Count: {response.ResponseDetails?.Count}");

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var validInputDetailsList = dispatcherMessage.GetExtraValue<string>(MediatorConst.ValidNidData)?.JsonDeserialize<List<DataInputRequest>>();

                Message message;
                ResultData resultData;
                List<ResultData> resultDataList = new();

                if (response.ResponseDetails != null)
                {
                    var ExistNationalCodes = response.ResponseDetails.Select((isSuccess, index) => new { isSuccess, data = inputRequest.Data[index] }).Where(x => x.isSuccess.IsSuccess).Select(x => x.data).ToList();

                    logger.LogInformation("ExistNationalCodes Count:" + ExistNationalCodes.Count);

                    for (int i = 0; i < response.ResponseDetails.Count; i++)
                    {
                        var item = response.ResponseDetails[i];

                        if (!item.IsSuccess && item.RsCode == (int)RsCodeType.Success && item.ResultData is null)
                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.RecordNotFoundGeneral);
                        else if (item.IsSuccess && item.RsCode == (int)RsCodeType.Success && item.ResultData != null)
                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.Success);
                        else
                            message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.CoreSourceName, item.RsCode.ToSafeString());

                        resultData = ResultData.Set(validInputDetailsList[i], message, item);
                        resultDataList.Add(resultData);
                    }
                }

                var invalidInputDetailsList = dispatcherMessage.GetExtraValue<string>(MediatorConst.InvalidNidData)?.JsonDeserialize<List<ResultDetails>>();

                if (invalidInputDetailsList != null && invalidInputDetailsList.Any())
                    foreach (var item in invalidInputDetailsList)
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.WrongInputParameters);
                        resultData = ResultData.Set(item, message);
                        resultDataList.Add(resultData);
                    }

                dispatcherMessage.EndPointResponse = Result.Set(inputRequest, resultDataList).ToSafeJson();
                dispatcherMessage.SetExtraValue(MediatorConst.NationalCodesResult, dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region Private Methods

        public static ResultDetails ValidateInputRequestRoot(ILogger logger, InputRequest inputRequest)
        {
            var data = inputRequest.Validate(logger);
            var resultDetails = new ResultDetails();
            if (data != null && data.Any())
                resultDetails = ResultDetails.CreateFailedRootData(data);

            return resultDetails;
        }

        private static List<ResultDetails> ValidateInputRequestDetail(InputRequest inputRequest)
        {
            var detialResults = new List<ResultDetails>();
            foreach (var item in inputRequest.Data)
            {
                var errors = item.ValidateDetailData();
                detialResults.Add(ResultDetails.CreateFailedResult(item, errors));
            }
            return detialResults;
        }

        #endregion
    }
}
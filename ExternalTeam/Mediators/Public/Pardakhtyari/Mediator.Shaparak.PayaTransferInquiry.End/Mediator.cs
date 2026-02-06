using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Shaparak.PayaTransferInquiry.End.Shares;
using Mediator.Shaparak.PayaTransferInquiry.End.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Shaparak.PayaTransferInquiry.End.Helpers;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Shaparak.PayaTransferInquiry.End.Models.SubModels;

namespace Mediator.Shaparak.PayaTransferInquiry.End
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Request}-{MediatorConst.PayaTransactionMediatorName}")?.JsonDeserialize<InputRequest>();

                var fromDoDate = dispatcherMessage.GetExtraValue<DateTime?>(MediatorConst.FromTransferDate)?.ToSepahDate()?.CheckPersianDateReturnByFormat();
                var toDoDate = dispatcherMessage.GetExtraValue<DateTime?>(MediatorConst.ToTransferDate)?.ToSepahDate()?.CheckPersianDateReturnByFormat();
                fromDoDate = string.IsNullOrWhiteSpace(fromDoDate) ? dispatcherMessage.ApiOptions[ConfigurationConst.FromDate] : fromDoDate;
                var fromRegistrationDate = dispatcherMessage.GetExtraValue<DateTime?>(MediatorConst.FromRegistrationDate);
                var toRegistrationDate = dispatcherMessage.GetExtraValue<DateTime?>(MediatorConst.ToRegistrationDate);
                var fromRegisterTime = fromRegistrationDate.HasValue ? $"{fromRegistrationDate.Value.Hour}:{fromRegistrationDate.Value.Minute}" : null;
                var toRegisterTime = toRegistrationDate.HasValue ? $"{toRegistrationDate.Value.Hour}:{toRegistrationDate.Value.Minute}" : null;

                //------
                var successPayaTransaction = dispatcherMessage.GetExtraValue<string>(MediatorConst.SuccessPayaTransactionList);
                var btmSuccessResponse = !string.IsNullOrEmpty(successPayaTransaction) ? successPayaTransaction.JsonDeserialize<List<BtmPayaInquiryResponse>>() : null;

                var outputRequest = GenerateOutput(
                    btmSuccessResponse != null && btmSuccessResponse.Any() ? btmSuccessResponse[0]?.SourceDepositNumber : string.Empty,
                    inputRequest,
                    fromDoDate,
                    toDoDate,
                    fromRegistrationDate.HasValue ? fromRegistrationDate?.ToSepahDate()?.CheckPersianDateReturnByFormat() : null,
                    toRegistrationDate.HasValue ? toRegistrationDate?.ToSepahDate()?.CheckPersianDateReturnByFormat() : null,
                    fromRegisterTime,
                    toRegisterTime,
                    dispatcherMessage.ApiOptions[ConfigurationConst.FirstResult]);

                if (outputRequest != null && outputRequest.Any())
                    dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(MediatorConst.UnknownErrorMessage, (int)ShaparakErrorCode.PublicError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var useBtm = dispatcherMessage.GetExtraValue<bool>(MediatorConst.UseBTM);
                var isBtmError = dispatcherMessage.GetExtraValue<bool>(MediatorConst.IsBtmError);
                logger.MediatorOutFlowCatch($"useBtm:{useBtm}-isBtmError:{isBtmError}");

                if (useBtm && isBtmError)
                {
                    var result = new List<ErrorResult> { ErrorResult.Create((int)ShaparakErrorCode.PublicError, "Internal system error") };
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }
                else
                {
                    

                    if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                        logger.MediatorOutFlowData("SearchPayaDetailsResponseIsEmpty");

                    var searchPayaDetailsResponse = dispatcherMessage.EndPointResponse?.JsonDeserialize<SearchPayaDetailsResponse>();

                    if (searchPayaDetailsResponse is null)
                        logger.MediatorOutFlowData("SearchPayaDetailsResponseIsNull");

                    if (searchPayaDetailsResponse?.ResultData?.FirstOrDefault().Errors?.FirstOrDefault().ErrorCode == 804)
                    {
                        var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.ProblemAnswering);
                        var result = new List<ErrorResult> { ErrorResult.Create((int)ShaparakErrorCode.PublicError, message.EnMessage) };
                        dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    }
                    else
                    {
                        var successPayaTransaction = dispatcherMessage.GetExtraValue<string>(MediatorConst.SuccessPayaTransactionList);
                        var unsuccessBtmPayaTransaction = dispatcherMessage.GetExtraValue<string>(MediatorConst.UnsuccessPayaTransactionList);
                        if (!dispatcherMessage.IsSuccessStatusCode && string.IsNullOrWhiteSpace(successPayaTransaction) && string.IsNullOrWhiteSpace(unsuccessBtmPayaTransaction))
                        {
                            logger.MediatorOutFlowData($"Un/SuccessPayaTransactionListIsEmpty");
                            dispatcherMessage.EndPointResponse = ((Array[])null).ToSafeJson();
                            dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                            return;
                        }

                        var searchPayaDetailsResultDataList = searchPayaDetailsResponse?.ResultData?.Where(x => x.IsSuccess)?.SelectMany(x => x.ResultData);
                        if (searchPayaDetailsResultDataList is null)
                            logger.MediatorOutFlowData("SearchPayaDetailsResultDataIsNull");

                        var results = new List<Result>();
                        var btmUnsuccessResponse = !string.IsNullOrWhiteSpace(unsuccessBtmPayaTransaction) ? unsuccessBtmPayaTransaction.JsonDeserialize<List<BtmPayaInquiryResponse>>() : null;
                        if (btmUnsuccessResponse != null && btmUnsuccessResponse.Any())
                        {
                            var btmResult = btmUnsuccessResponse.Select(Result.CreateByUnsuccessPayaTransaction).ToList();
                            results.AddRange(btmResult);
                        }

                        var btmSuccessResponse = !string.IsNullOrEmpty(successPayaTransaction) ? successPayaTransaction.JsonDeserialize<List<BtmPayaInquiryResponse>>() : null;
                        if (btmSuccessResponse != null && btmSuccessResponse.Any())
                        {
                            if (searchPayaDetailsResultDataList != null && searchPayaDetailsResultDataList.Any())
                            {
                                var result = searchPayaDetailsResultDataList.Join(btmSuccessResponse,
                                 p => p.RefrenceNumber,
                                 b => b.EndToEndId,
                                 (p, b) => Result.CreateWithPayaTransferAndBtmResponse(p, b)).ToList();
                                results.AddRange(result);
                            }
                            else
                            {
                                var result = btmSuccessResponse.Select(Result.CreateWithBtmResponse).ToList();
                                results.AddRange(result);
                            }
                            searchPayaDetailsResultDataList = searchPayaDetailsResultDataList?.Where(x => !btmSuccessResponse.Select(b => b.EndToEndId).Contains(x.TransactionNumber));
                        }

                        searchPayaDetailsResultDataList = FilterResultData(dispatcherMessage, searchPayaDetailsResultDataList);

                        if (searchPayaDetailsResultDataList != null && searchPayaDetailsResultDataList.Any())
                        {
                            var result = searchPayaDetailsResultDataList.Select(Result.CreateWithPayaDetailsResponse).ToList();
                            results.AddRange(result);
                        }

                        if (results != null && results.Any())
                            results = FilterResultData(dispatcherMessage, results);

                        if (results != null && results.Any())
                        {
                            dispatcherMessage.EndPointResponse = results.OrderBy(x => x.RegistrationDate).ToSafeJson();
                            dispatcherMessage.StatusCode = HttpStatusCode.OK;
                        }
                        else
                            dispatcherMessage.EndPointResponse = ((Array[])null).ToSafeJson();
                    }
                }
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(MediatorConst.UnknownErrorMessage, (int)ShaparakErrorCode.PublicError);
            }
        }

        #region PRIVATE METHODS

        private List<OutputRequest> GenerateOutput(string sourceIban, InputRequest inputRequest,
                    string fromDoDate,
                    string toDoDate,
                    string fromRegistrationDate,
                    string toRegistrationDate,
                    string fromRegisterTime,
                    string toRegisterTime,
                    string firstResult)
        {
            var outputRequestList = new List<OutputRequest>();
            //var sourceIbanFilter = inputRequest.SourceIbans.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
            //if (sourceIbanFilter != null && sourceIbanFilter.Any())
            //foreach (var sourceIban in sourceIbanFilter)
            if (!string.IsNullOrWhiteSpace(sourceIban))
                outputRequestList.Add(OutputRequest.CreateWithDepositNumber(inputRequest, sourceIban, fromDoDate, toDoDate, fromRegistrationDate, toRegistrationDate, fromRegisterTime, toRegisterTime, firstResult));
            else
            {
                var endToEndIdFilter = inputRequest.EndToEndIds?.Where(x => !string.IsNullOrWhiteSpace(x))?.ToList();
                if (endToEndIdFilter != null && endToEndIdFilter.Any())
                    foreach (var endToEndId in endToEndIdFilter)
                        outputRequestList.Add(OutputRequest.CreateWithTransactionNumber(inputRequest, endToEndId, fromDoDate, toDoDate, fromRegistrationDate, toRegistrationDate, fromRegisterTime, toRegisterTime, firstResult));
            }
            return outputRequestList;
        }

        private (string formDate, bool isSearchedByFromTrxDate) ValidateFromData(DateTime? fromTransferDate, DateTime? fromRegistrationDate)
        {
            var isSearchedByFromTrxDate = true;
            var fromDate = string.Empty;
            if (fromTransferDate.HasValue)
            {
                (fromDate, isSearchedByFromTrxDate) =
                    fromRegistrationDate.HasValue
                    ? (fromTransferDate.Value > fromRegistrationDate.Value ? (fromTransferDate.Value.ToSepahDate().CheckPersianDateReturnByFormat(), true) : (fromRegistrationDate.Value.ToSepahDate().CheckPersianDateReturnByFormat(), false))
                    : (fromTransferDate.Value.ToSepahDate().CheckPersianDateReturnByFormat(), true);
            }
            else
                (fromDate, isSearchedByFromTrxDate) = fromRegistrationDate.HasValue
                    ? (fromRegistrationDate.Value.ToSepahDate().CheckPersianDateReturnByFormat(), false)
                    : (string.Empty, false);
            return (fromDate, isSearchedByFromTrxDate);

        }

        private (string toDate, bool isSearchedByToTrxDate) ValidateToDate(DateTime? toTransferDate, DateTime? toRegistrationDate)
        {
            var isSearchedByToTrxDate = true;
            var toDate = string.Empty;
            if (toTransferDate.HasValue)
            {
                (toDate, isSearchedByToTrxDate) = toRegistrationDate.HasValue ?
                             toTransferDate.Value > toRegistrationDate.Value ?
                                (toTransferDate.Value.ToSepahDate().CheckPersianDateReturnByFormat(), true) :
                                (toRegistrationDate.Value.ToSepahDate().CheckPersianDateReturnByFormat(), false)
                           : (toTransferDate.Value.ToSepahDate().CheckPersianDateReturnByFormat(), true);
            }
            else
                (toDate, isSearchedByToTrxDate) = toRegistrationDate.HasValue ?
                                               (toRegistrationDate.Value.ToSepahDate().CheckPersianDateReturnByFormat(), false) :
                                               (string.Empty, false);
            return (toDate, isSearchedByToTrxDate);
        }

        private IEnumerable<SearchPayaDetailsResultData> FilterResultData(IDispatcherMessage dispatcherMessage, IEnumerable<SearchPayaDetailsResultData> resultDataList)
        {
            var inputRequest = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Request}-{MediatorConst.PayaTransactionMediatorName}")?.JsonDeserialize<InputRequest>();

            if ((inputRequest.ReferenceNumbers != null && inputRequest.ReferenceNumbers.Any()) || (inputRequest.TrackingNumbers != null && inputRequest.TrackingNumbers.Any()))
                return null;

            if (!string.IsNullOrWhiteSpace(inputRequest.Status))
                resultDataList = resultDataList?.Where(x => CommonHelper.MapStatusForeign(x.ForeignState) == inputRequest.Status.ToSafeInt());

            if (inputRequest.SourceIbans != null && inputRequest.SourceIbans.Any())
                resultDataList = resultDataList?.Where(x => inputRequest.SourceIbans.Contains(x.SourceIban));

            if (inputRequest.DestinationIbans != null && inputRequest.DestinationIbans.Any())
                resultDataList = resultDataList?.Where(x => inputRequest.DestinationIbans.Contains(x.DestinationIban));

            if (inputRequest.EndToEndIds != null && inputRequest.EndToEndIds.Any())
                resultDataList = resultDataList?.Where(x => inputRequest.EndToEndIds.Contains(x.TransactionNumber));

            var fromRegistrationDate = dispatcherMessage.GetExtraValue<DateTime?>(MediatorConst.FromRegistrationDate);
            var toRegistrationDate = dispatcherMessage.GetExtraValue<DateTime?>(MediatorConst.ToRegistrationDate);
            var fromTransferDate = dispatcherMessage.GetExtraValue<DateTime?>(MediatorConst.FromTransferDate);
            var toTransferDate = dispatcherMessage.GetExtraValue<DateTime?>(MediatorConst.ToTransferDate);

            if (toRegistrationDate != null)
                resultDataList = resultDataList?.Where(x => CommonHelper.GetGregorianDate(x.TransactionDateTime) <= toRegistrationDate);
            else if (toTransferDate != null)
                resultDataList = resultDataList?.Where(x => CommonHelper.GetGregorianDate(x.TransactionDateTime) <= toTransferDate);

            if (fromRegistrationDate != null)
                resultDataList = resultDataList?.Where(x => CommonHelper.GetGregorianDate(x.TransactionDateTime) >= fromRegistrationDate);
            else if (fromTransferDate != null)
                resultDataList = resultDataList?.Where(x => CommonHelper.GetGregorianDate(x.TransactionDateTime) >= fromTransferDate);

            return resultDataList;
        }

        private List<Result> FilterResultData(IDispatcherMessage dispatcherMessage, IEnumerable<Result> resultDataList)
        {
            var inputRequest = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Request}-{MediatorConst.PayaTransactionMediatorName}")?.JsonDeserialize<InputRequest>();

            if (!string.IsNullOrWhiteSpace(inputRequest.Status))
                resultDataList = resultDataList?.Where(x => x.Status == inputRequest.Status.ToSafeInt());

            if (inputRequest.SourceIbans != null && inputRequest.SourceIbans.Any())
                resultDataList = resultDataList?.Where(x => inputRequest.SourceIbans.Contains(x.SourceIban));

            if (inputRequest.DestinationIbans != null && inputRequest.DestinationIbans.Any())
                resultDataList = resultDataList?.Where(x => inputRequest.DestinationIbans.Contains(x.DestinationIban));

            if (inputRequest.EndToEndIds != null && inputRequest.EndToEndIds.Any())
                resultDataList = resultDataList?.Where(x => inputRequest.EndToEndIds.Contains(x.TransactionId));

            if (inputRequest.ReferenceNumbers != null && inputRequest.ReferenceNumbers.Any())
                resultDataList = resultDataList?.Where(x => inputRequest.ReferenceNumbers.Contains(x.ReferenceNumber));

            if (inputRequest.TrackingNumbers != null && inputRequest.TrackingNumbers.Any())
                resultDataList = resultDataList?.Where(x => inputRequest.TrackingNumbers.Contains(x.TrackingNumber));

            if (!string.IsNullOrEmpty(inputRequest.FromAmount))
                resultDataList = resultDataList?.Where(x => x.Amount.ToSafeLong() >= inputRequest.FromAmount.ToSafeLong());

            if (!string.IsNullOrEmpty(inputRequest.ToAmount))
                resultDataList = resultDataList?.Where(x => x.Amount.ToSafeLong() <= inputRequest.ToAmount.ToSafeLong());

            var fromRegistrationDate = dispatcherMessage.GetExtraValue<DateTime?>(MediatorConst.FromRegistrationDate);
            var toRegistrationDate = dispatcherMessage.GetExtraValue<DateTime?>(MediatorConst.ToRegistrationDate);
            var fromTransferDate = dispatcherMessage.GetExtraValue<DateTime?>(MediatorConst.FromTransferDate);
            var toTransferDate = dispatcherMessage.GetExtraValue<DateTime?>(MediatorConst.ToTransferDate);

            if (toRegistrationDate != null)
                resultDataList = resultDataList?.Where(x => CommonHelper.TimeStampToLocalTime(x.RegistrationDate) <= toRegistrationDate);
            else if (toTransferDate != null)
                resultDataList = resultDataList?.Where(x => CommonHelper.TimeStampToLocalTime(x.TransactionDate) <= toTransferDate);

            if (fromRegistrationDate != null)
                resultDataList = resultDataList?.Where(x => CommonHelper.TimeStampToLocalTime(x.RegistrationDate) >= fromRegistrationDate);
            else if (fromTransferDate != null)
                resultDataList = resultDataList?.Where(x => CommonHelper.TimeStampToLocalTime(x.TransactionDate) >= fromTransferDate);

            return resultDataList?.ToList();
        }

        #endregion
    }
}


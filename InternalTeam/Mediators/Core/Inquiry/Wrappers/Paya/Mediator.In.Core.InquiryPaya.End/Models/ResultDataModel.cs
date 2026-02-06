using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.InquiryPaya.End.Models
{
    public class ResultDataModel
    {
        public string TransactionStatus { get; set; }
        public string ErrorMessege { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionKind { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionDate { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionCode { get; set; }
        public Result Result { get; set; }


        public static ResultDataModel Set(string transactionKind,
                                          PayaResponseModel payaResultModel = null,
                                          PodPayaResponseModel podResultModel = null,
                                          BatchPayaResponseModel batchPayaResponseModel = null,
                                          BatchPodPayaResponseModel batchPodPayaResponseModel = null,
                                          CompleteSettlementResponseModel completeSettlementList = null,
                                          BtmAsyncRequestReportResponse btmAsyncRequestReportResponse = null)
        {

            if (payaResultModel == null && podResultModel == null && batchPayaResponseModel == null && batchPodPayaResponseModel == null
                && completeSettlementList == null && btmAsyncRequestReportResponse == null)
                return null;
            else

                return new ResultDataModel
                {
                    TransactionCode = transactionKind == "Paya" && podResultModel != null ? podResultModel.ResultData?.ReferenceNumber : null,
                    TransactionKind = transactionKind,
                    Result = Result.Set(transactionKind, payaResultModel, podResultModel, batchPayaResponseModel, batchPodPayaResponseModel, completeSettlementList, btmAsyncRequestReportResponse)
                };

        }

    }

    public class Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IssuerMessage { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public PayaResult PayaResult { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultSearchGroupPaya> SuccessBatchPaya { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<UnSuccessBatch> UnSuccessBatchPaya { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? RsCode { get; set; }


        public static Result Set(string transactionKind,
                                PayaResponseModel payaResultModel = null,
                                PodPayaResponseModel podResultModel = null,
                                BatchPayaResponseModel batchPayaResponseModel = null,
                                BatchPodPayaResponseModel batchPodPayaResponseModel = null,
                                CompleteSettlementResponseModel completeSettlementList = null,
                                BtmAsyncRequestReportResponse btmAsyncRequestReportResponse = null)

        {
            List<ResultSearchGroupPaya> successBatchPaya = new List<ResultSearchGroupPaya>();
            var unsuccessBatchPaya = new List<UnSuccessBatch>();
            if (transactionKind == "Paya" && payaResultModel != null)
                return new Result
                {
                    IssuerMessage = payaResultModel.Message,
                    PayaResult = payaResultModel.IsSuccess ? payaResultModel.ResultData.FirstOrDefault() : null,
                    RsCode = payaResultModel.RsCode
                };

            else if (transactionKind == "Paya" && podResultModel != null)
            {

                return new Result
                {
                    IssuerMessage = podResultModel.Message,
                    PayaResult = podResultModel.IsSuccess ? ConvertCompleteSettelmentToPaya(podResultModel) : null,
                    RsCode = podResultModel.RsCode
                };

            }
            else if (transactionKind == "BatchPaya")
            {
                if (batchPayaResponseModel != null)
                {
                    successBatchPaya = batchPayaResponseModel?.ResultData?.SearchGroupPaya;
                    successBatchPaya = successBatchPaya == null ? new List<ResultSearchGroupPaya>() : successBatchPaya;

                }
                if (batchPodPayaResponseModel != null)
                {
                    var successBatchPod = batchPodPayaResponseModel?.ResultData?.Where(x => x.IsSuccess == "1.0");
                    if (successBatchPod.AnyNotNull())
                        successBatchPaya.AddRange(successBatchPod.Select(x => new ResultSearchGroupPaya
                        {
                            Amount = x.Amount.ToSafeDecimal(),
                            DestinationIban = x.DestinationToolId,
                            EndNew = x.RefferenceNumber,
                            IsSuccess = Convert.ToBoolean(Convert.ToDecimal(x.IsSuccess)),
                            TransactionId = x.TransactionId,
                            // NewFormatState =$"{GetCore4Status(x.SettlementStatus)}()"
                            NewFormatState =  x.SettlementStatus

                        }).ToList());
                    successBatchPaya = successBatchPaya == null ? new List<ResultSearchGroupPaya>() : successBatchPaya;
                }
                else if (completeSettlementList != null)
                {
                    successBatchPaya.AddRange(completeSettlementList.ResultData?.Where(x => x.ResultData?.Result != null & x.RsCode == 1).ToList().Select(x =>

                    new ResultSearchGroupPaya
                    {
                        Amount = (decimal)x?.ResultData?.Result?.FirstOrDefault()?.Amount,
                        DestinationIban = x?.ResultData?.Result?.FirstOrDefault()?.DestinationToolId,
                        EndNew = x?.ResultData?.ReferenceNumber,
                        NewFormatState = x?.ResultData?.Result?.FirstOrDefault()?.Status,
                        TransactionId = x?.ResultData?.Result?.FirstOrDefault()?.TransactionId,
                        IsSuccess = (bool)x?.IsSuccess
                    }).ToList());


                    unsuccessBatchPaya.AddRange(completeSettlementList.ResultData.Where(x => x.RsCode != 1 & x.RsCode != 804 & x.RsCode != 805).ToList().Select(y => new UnSuccessBatch
                    {
                        IsSuccess = false,
                       TransactionId= y?.ResultData?.Result?.FirstOrDefault()?.TransactionId,
                        RsCode = 4127,
                        Message = "پاسخی از سرویس دهنده دریافت نشد لطفا چند دقیقه دیگر مجددا جهت استعلام تلاش نمایید"
                    }
                     ).ToList());
                }

                unsuccessBatchPaya.AddRange(GenerateUnsuccessBatchResponse(btmAsyncRequestReportResponse));
                return new Result
                {
                    SuccessBatchPaya = successBatchPaya.Any() ? successBatchPaya : [],
                    UnSuccessBatchPaya = unsuccessBatchPaya != null && unsuccessBatchPaya.AnyNotNull() ? unsuccessBatchPaya : [],
                    RsCode = null
                };
            }
            else
                return null;
        }

        private static List<UnSuccessBatch> GenerateUnsuccessBatchResponse(BtmAsyncRequestReportResponse asyncRequestReport)
        {
            var indexes = new List<string> { "-1", "-2", "-3", "-4", "-5", "-6", "-7", "-8", "-9" };

            var unSuccessBatch = asyncRequestReport?.ResultData?.ResultData?
                .Where(report => report.RsCode != 1 && report.RsCode != 2328)
                .Select(item => new UnSuccessBatch
                {
                    IsSuccess = item.IsSuccess,
                    Message = item.Message,
                    RsCode = item.RsCode,
                    TransactionId = indexes.Contains(item.TransactionId?[^2..]) ?
                    item.TransactionId?[..^2] : item.TransactionId

                })
                .ToList();
            if (unSuccessBatch.AnyNotNull())
                return unSuccessBatch;
            else
                return new List<UnSuccessBatch>();

        }

        private static PayaResult ConvertCompleteSettelmentToPaya(PodPayaResponseModel podResultModel)
        {
            try
            {
                if (podResultModel.ResultData != null && podResultModel.ResultData.Result.AnyNotNull())
                {
                    var firstRecord = podResultModel.ResultData.Result.FirstOrDefault();
                    if (firstRecord != null)
                    {
                        return new PayaResult
                        {
                            AccountName = firstRecord.RecieverName + " " + firstRecord.RecieverLastName,
                            Amount = firstRecord.Amount.ToSafeString(),
                            DestinationIban = firstRecord.DestinationToolId,
                            ExecutionDate = firstRecord.DoneDate,
                            TransactionDateTime = firstRecord.TransactionDate,
                            // State = GetCore3Status(firstRecord.Status), 
                            State = firstRecord.Status,
                            SourceComment = firstRecord.Description,
                            // ForeignState = GetCore4Status(firstRecord.Status),
                            ForeignState = firstRecord.Status,
                            RefrenceNumber = firstRecord.ReferenceId,
                            NewFormatState = firstRecord.Status

                        };
                    }
                }
                return null;
            }
            catch (Exception ex)
            {

                throw;
            }
        }


        //private static string GetCore3Status(string podStatus)
        //{
        //    if (!string.IsNullOrEmpty(podStatus) && StatusMapping3.TryGetValue(podStatus, out string value))
        //    {
        //        return value;
        //    }
        //    else
        //    {
        //        //throw new MediatorException("ACH status not found", 1138);
        //        return podStatus;
        //    }
        //}

        //private static readonly Dictionary<string, string> StatusMapping3 = new Dictionary<string, string>
        //{
        //    //{ "Pod", "Core3" },
        //    { "REQUESTED_SETTLEMENT", "registered" },
        //    { "SENT_SETTLEMENT", "registered" },
        //    { "SETTLEMENT_CANCELED", "registered" },
        //    { "REJECTED_SETTLEMENT", "rejected" },
        //    { "SENT_SETTLEMENT", "sent" },
        //    { "DONE_SETTLEMENT", "sent_recieved" },
        //   // { "REJECTED_SETTLEMENT", "sent_recieved" },
        //    { "SETTLEMENT_WAIT_FOR_SENDING", "registered" },
        //    { "SETTLEMENT_SENDING_TO_BANK", "sent" },

        //};

        //private static string GetCore4Status(string podStatus)
        //{
        //    if (!string.IsNullOrEmpty(podStatus) && StatusMapping4.TryGetValue(podStatus, out string value))
        //    {
        //        return value;
        //    }
        //    else
        //    {
        //        //throw new MediatorException("ACH status not found", 1138);
        //        return podStatus;
        //    }
        //}

        //private static readonly Dictionary<string, string> StatusMapping4 = new Dictionary<string, string>
        //{
        //    //{ "Pod", "Core4" },
        //    { "REQUESTED_SETTLEMENT", "ACH_CT_REGISTER_STATE" },
        //    { "SENT_SETTLEMENT", "ACH_CT_CONFIRM_STATE" },
        //    { "SETTLEMENT_CANCELED", "ACH_CT_CANCEL_STATE" },
        //    { "REJECTED_SETTLEMENT", "ACH_CT_REJECTED_BY_DEST_BANK_STATE" },
        //    { "SENT_SETTLEMENT", "ACH_CT_WRITTEN_IN_FILE_STATE" },
        //    { "DONE_SETTLEMENT", "ACH_CT_ACCEPTED_BY_RR" },
        //   // { "REJECTED_SETTLEMENT", "sent_recieved" },
        //    { "SETTLEMENT_WAIT_FOR_SENDING", "ACH_CT_REGISTER_STATE" },
        //    { "SETTLEMENT_SENDING_TO_BANK", "ACH_CT_WRITTEN_IN_FILE_STATE" },
        //};

    }
}

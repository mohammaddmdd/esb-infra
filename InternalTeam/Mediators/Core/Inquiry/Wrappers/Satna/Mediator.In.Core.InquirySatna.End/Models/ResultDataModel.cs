using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.InquirySatna.End.Models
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
                                          SatnaResponseModel satnaResultModel = null,
                                          PodSatnaResponseModel podResultModel = null,
                                          BatchSatnaResponseModel batchSatnaResponseModel = null,
                                          BatchPodSatnaResponseModel batchPodSatnaResponseModel = null,
                                          CompleteSettlementResponseModel completeSettlementResponseModel = null,
                                          BtmAsyncRequestReportResponse btmAsyncRequestReportResponse = null)
        {

            if (satnaResultModel == null && podResultModel == null && batchSatnaResponseModel == null && batchPodSatnaResponseModel == null && completeSettlementResponseModel == null && btmAsyncRequestReportResponse == null)
                return null;
            else

                return new ResultDataModel
                {

                    TransactionCode = transactionKind == "Satna" && podResultModel != null ? podResultModel.ResultData?.ReferenceNumber : null,
                    TransactionKind = transactionKind,
                    Result = Result.Set(transactionKind, satnaResultModel, podResultModel, batchSatnaResponseModel, batchPodSatnaResponseModel, completeSettlementResponseModel, btmAsyncRequestReportResponse)
                };

        }

    }

    public class Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IssuerMessage { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SatnaResult SatnaResult { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultSearchGroupSatna> SuccessBatchSatna { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<UnSuccessBatch> UnSuccessBatchSatna { get; set; }
        public int? RsCode { get; set; }


        public static Result Set(string transactionKind,
                                SatnaResponseModel satnaResultModel = null,
                                PodSatnaResponseModel podResultModel = null,
                                BatchSatnaResponseModel batchSatnaResponseModel = null,
                                BatchPodSatnaResponseModel batchPodSatnaResponseModel = null,
                                CompleteSettlementResponseModel completeSettlementResponseModel = null,
                                BtmAsyncRequestReportResponse btmAsyncRequestReportResponse = null)

        {
            List<ResultSearchGroupSatna> successBatchSatna = new List<ResultSearchGroupSatna>();
            var unsuccessBatchSatna = new List<UnSuccessBatch>();

            if (transactionKind == "Satna" && satnaResultModel != null)
                return new Result
                {
                    IssuerMessage = satnaResultModel.Message,
                    SatnaResult = satnaResultModel.IsSuccess ? satnaResultModel.ResultData.FirstOrDefault() : null,
                    RsCode = satnaResultModel.RsCode
                };

            else if (transactionKind == "Satna" && podResultModel != null)
            {

                return new Result
                {
                    IssuerMessage = podResultModel.Message,
                    SatnaResult = podResultModel.IsSuccess ? ConvertCompleteSettelmentToSatna(podResultModel) : null,
                    RsCode = podResultModel.RsCode
                };

            }
            else if (transactionKind == "BatchSatna")
            {
                if (batchSatnaResponseModel != null)
                {
                    successBatchSatna = batchSatnaResponseModel?.ResultData?.SearchGroupSatna;
                    successBatchSatna = successBatchSatna == null ? new List<ResultSearchGroupSatna>() : successBatchSatna;

                }
                if (batchPodSatnaResponseModel != null)
                {
                    var successBatchPod = batchPodSatnaResponseModel?.ResultData?.Where(x => x.IsSuccess == "1.0");
                    if (successBatchPod.AnyNotNull())
                        successBatchSatna.AddRange(successBatchPod.Select(x => new ResultSearchGroupSatna
                        {
                            TransactionId = x.TransactionId,
                            IsSuccess = Convert.ToBoolean(Convert.ToDecimal(x.IsSuccess)),
                            Amount = x.Amount.ToSafeDecimal(),
                            DestinationIban = x.DestinationToolId,
                            StatusValue = x.SettlementStatus,
                            UserReferenceNumber = x.RefferenceNumber,

                        }).ToList());
                    successBatchSatna = successBatchSatna == null ? new List<ResultSearchGroupSatna>() : successBatchSatna;
                }
                else if (completeSettlementResponseModel != null)
                {
                    successBatchSatna.AddRange(completeSettlementResponseModel.ResultData?.Where(x => x.ResultData?.Result != null & x.RsCode == 1).ToList().Select(x =>
                    new ResultSearchGroupSatna
                    {
                        Amount = x?.ResultData?.Result?.FirstOrDefault()?.Amount ?? 0,
                        DestinationIban = x?.ResultData?.Result?.FirstOrDefault()?.DestinationToolId,
                        IsSuccess = (bool)x?.IsSuccess,
                        StatusValue = x?.ResultData?.Result?.FirstOrDefault()?.Status,
                        TransactionId = x?.ResultData?.Result?.FirstOrDefault()?.TransactionId,
                        UserReferenceNumber = x?.ResultData?.ReferenceNumber,

                    }).ToList());

                    unsuccessBatchSatna.AddRange(completeSettlementResponseModel.ResultData.Where(x => x.RsCode != 1 & x.RsCode != 804 & x.RsCode != 805).ToList().Select(y => new UnSuccessBatch
                    {
                        IsSuccess = false,
                        TransactionId = y?.ResultData?.Result?.FirstOrDefault()?.TransactionId,
                        RsCode = 4127,
                        Message = "پاسخی از سرویس دهنده دریافت نشد لطفا چند دقیقه دیگر مجددا جهت استعلام تلاش نمایید"

                    }).ToList());
                }
                
                unsuccessBatchSatna.AddRange(GenerateUnsuccessBatchResponse(btmAsyncRequestReportResponse));
                return new Result
                {
                    SuccessBatchSatna = successBatchSatna.Any() ? successBatchSatna : [],
                    UnSuccessBatchSatna = unsuccessBatchSatna != null && unsuccessBatchSatna.AnyNotNull() ? unsuccessBatchSatna : [],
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

        private static SatnaResult ConvertCompleteSettelmentToSatna(PodSatnaResponseModel podResultModel)
        {
            try
            {
                if (podResultModel.ResultData != null && podResultModel.ResultData.Result.AnyNotNull())
                {
                    var firstRecord = podResultModel.ResultData.Result.FirstOrDefault();
                    if (firstRecord != null)
                    {
                        return new SatnaResult
                        {
                            SourceReturnDepositNumber = firstRecord.ReturnDepositNumber,
                            Amount = firstRecord.Amount.ToSafeString(),
                            SourceName = firstRecord.FirstName,
                            SourceLastName = firstRecord.LastName,
                            RecieverName = firstRecord.RecieverName,
                            RecieverLastName = firstRecord.RecieverLastName,
                            RecieverDepositNumber = firstRecord.DestinationToolId,
                            SendDate = firstRecord.SendToBankDate,
                            SendTime = firstRecord.SendToBankDate,
                            StatusCode = firstRecord.Status,
                            DueDate = firstRecord.DoneDate,
                            ReferenceNumber = firstRecord.ReferenceId,
                            UserReferenceNumber = podResultModel?.ResultData?.ReferenceNumber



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

       
    }
}

using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.InquiryIssueDocument.End.Models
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


        public static ResultDataModel Set(InquiryDepositServicesResponseModel issueDocumentResponseModel,
            PodIssueDocumentResponseModel podIssueDocumentResponse,
            BatchPodPayaResponseModel batchPodIssueDocumentResponse,
            CompleteSettlementResponseModel completeSettlementList,
            BtmAsyncRequestReportResponse btmAsyncRequestReportResponse,
            bool isBatchIssueDoc = false)
        {

            if (issueDocumentResponseModel == null && podIssueDocumentResponse == null && batchPodIssueDocumentResponse == null && completeSettlementList == null && btmAsyncRequestReportResponse == null) return null;
            else
            {
                List<ResultSearchGroupIssueDocument> successBatchIssueDocument = new List<ResultSearchGroupIssueDocument>();
                var unsuccessBatchIssueDocument = new List<UnSuccessBatch>();

                var resultBatch = new ResultDataModel
                {
                    TransactionKind = "BatchIssueDocument",
                    Result = new Result
                    {
                        SuccessBatchIssueDocument = new List<ResultSearchGroupIssueDocument>(),
                        UnSuccessBatchIssueDocument = new List<UnSuccessBatch>(),
                        RsCode = null
                    }
                };

                if (issueDocumentResponseModel != null)
                {
                    if (!isBatchIssueDoc)
                        return new ResultDataModel
                        {
                            TransactionCode = issueDocumentResponseModel.ResultData != null ? issueDocumentResponseModel.ResultData.IssueDocumentInfoList.FirstOrDefault().TransactionCode : null,
                            TransactionKind = "IssueDocument",
                            Result = Result.Set(issueDocumentResponseModel, podIssueDocumentResponse)
                        };
                    else
                    {
                        if (issueDocumentResponseModel.IsSuccess)
                            successBatchIssueDocument = issueDocumentResponseModel.ResultData?.IssueDocumentInfoList?.Select(x => new ResultSearchGroupIssueDocument
                            {
                                TransactionId = x.TransactionId,
                                IsSuccess = true,
                                Message = "عمليات با موفقيت انجام شد",
                                RsCode = 1,
                                TransactionDate = x.TransactionDate,
                                TransactionCode = x.TransactionCode,
                                DocumentNumber =x.DocumentNumber

                            }).ToList();
                        successBatchIssueDocument = successBatchIssueDocument == null ? new List<ResultSearchGroupIssueDocument>() : successBatchIssueDocument;
 
                        resultBatch.Result.SuccessBatchIssueDocument = successBatchIssueDocument;
                        resultBatch.Result.UnSuccessBatchIssueDocument = GenerateUnsuccessBatchResponse(btmAsyncRequestReportResponse);
                    }
                }
                else if (podIssueDocumentResponse != null)
                    return new ResultDataModel
                    {
                        TransactionCode = podIssueDocumentResponse.ResultData?.ReferenceNumber,
                        TransactionKind = "IssueDocument",
                        Result = Result.Set(issueDocumentResponseModel, podIssueDocumentResponse)
                    };
              
                if(batchPodIssueDocumentResponse != null || (completeSettlementList != null && completeSettlementList.ResultData != null && completeSettlementList.ResultData.Any()))
                {

                    if (batchPodIssueDocumentResponse != null)
                    {
                        var successBatchPod = batchPodIssueDocumentResponse?.ResultData?.Where(x => x.IsSuccess == "1.0");
                        if (successBatchPod.AnyNotNull())
                            successBatchIssueDocument = successBatchPod.Select(x => new ResultSearchGroupIssueDocument
                            {
                                TransactionId = x.TransactionId,
                                IsSuccess = Convert.ToBoolean(Convert.ToDecimal(x.IsSuccess)),
                                Message = x.Message,
                                RsCode = Convert.ToInt32(Convert.ToDecimal(x.RsCode)),
                                TransactionDate = x.DoneDate,
                                TransactionCode = x.RefferenceNumber

                            }).ToList();
                        successBatchIssueDocument = successBatchIssueDocument == null ? new List<ResultSearchGroupIssueDocument>() : successBatchIssueDocument;

                        resultBatch.Result.SuccessBatchIssueDocument.AddRange(successBatchIssueDocument);
                       
                    }
                    else
                    {
                        successBatchIssueDocument = new List<ResultSearchGroupIssueDocument>();
                        foreach (var item in completeSettlementList?.ResultData.Where(x => x.RsCode == 1).ToList())
                        {
                            successBatchIssueDocument.Add(new ResultSearchGroupIssueDocument
                            {
                                TransactionId = item.ResultData?.Result?.FirstOrDefault()?.TransactionId,
                                IsSuccess = item.IsSuccess,
                                Message = item.Message,
                                RsCode = item.RsCode,
                                TransactionDate = item.ResultData?.Result?.FirstOrDefault()?.DoneDate,
                                TransactionCode = item.ResultData?.ReferenceNumber,

                            });
                        }

                        unsuccessBatchIssueDocument.AddRange(completeSettlementList.ResultData.Where(x => x.RsCode != 1 & x.RsCode != 804 & x.RsCode != 805).ToList().Select(y => new UnSuccessBatch
                        {
                            IsSuccess = false,
                            TransactionId= y?.ResultData?.Result?.FirstOrDefault()?.TransactionId,
                            RsCode = 4127,
                            Message = "پاسخی از سرویس دهنده دریافت نشد لطفا چند دقیقه دیگر مجددا جهت استعلام تلاش نمایید"

                        }).ToList());
                        
                        resultBatch.Result.SuccessBatchIssueDocument.AddRange(successBatchIssueDocument);
                        if(unsuccessBatchIssueDocument != null && unsuccessBatchIssueDocument.AnyNotNull())
                        resultBatch.Result.UnSuccessBatchIssueDocument.AddRange(unsuccessBatchIssueDocument);

                        if (!resultBatch.Result.SuccessBatchIssueDocument.Any())
                            resultBatch.Result.SuccessBatchIssueDocument = [];

                        if (!resultBatch.Result.UnSuccessBatchIssueDocument.Any())
                            resultBatch.Result.UnSuccessBatchIssueDocument = [];
                    }
                }
                return resultBatch;
            }
        }


        private static List<UnSuccessBatch> GenerateUnsuccessBatchResponse(BtmAsyncRequestReportResponse asyncRequestReport)
        {
            var indexes = new List<string> { "-1", "-2", "-3", "-4", "-5", "-6", "-7", "-8", "-9" };

            var unSuccessBatch = asyncRequestReport?.ResultData?.ResultData?
                .Where(report => report.RsCode != 1 && report.RsCode!=2328)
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
    }

    public class Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IssuerMessage { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DocumentNumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultSearchGroupIssueDocument> SuccessBatchIssueDocument { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<UnSuccessBatch> UnSuccessBatchIssueDocument { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? RsCode { get; set; }


        public static Result Set(InquiryDepositServicesResponseModel issueDocumentResponseModel, PodIssueDocumentResponseModel podIssueDocumentResponse)

        {
            if (issueDocumentResponseModel != null)
                return new Result
                {
                    RsCode = issueDocumentResponseModel.RsCode == 1055 ? 1122 : issueDocumentResponseModel.RsCode,
                    IssuerMessage = issueDocumentResponseModel.Message,
                    DocumentNumber = issueDocumentResponseModel.RsCode == 1 ? issueDocumentResponseModel.ResultData.IssueDocumentInfoList?.FirstOrDefault().DocumentNumber : null
                };
            else
                return new Result
                {
                    RsCode = podIssueDocumentResponse.RsCode == 1055 ? 1122 : podIssueDocumentResponse.RsCode,
                    IssuerMessage = podIssueDocumentResponse.Message,
                };
        }
    }


}

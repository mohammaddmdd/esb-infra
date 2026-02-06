using Mediator.In.Core.InquiaryFinalTrxStatus.End.Models.Responses;
using Mediator.In.Core.InquiaryFinalTrxStatus.End.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.In.Core.InquiaryFinalTrxStatus.End.Models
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

        public static ResultDataModel Set(TransactionModel transactionModel,
                                          TransactionState finalTransactionStatus,
                                          bool isValidClient,
                                          ResultModel resultModel,
                                         bool isBatch, string transactionKind,string bankName,
                                         AsyncRequestReportResponseModel asyncRequestReportResponseModel = null)
        {

            if (resultModel == null && transactionModel == null && finalTransactionStatus == TransactionState.Success && asyncRequestReportResponseModel ==null)
                return null;
            else
            {
                var trxKind = resultModel?.ResultData?.TransactionKind != null ? resultModel?.ResultData?.TransactionKind :
                    transactionModel?.TransactionKind != null ? Enum.GetName(typeof(TransactionKind), transactionModel?.TransactionKind) : transactionKind;

                return new ResultDataModel
                {
                    TransactionStatus = ( asyncRequestReportResponseModel!=null && string.IsNullOrEmpty(trxKind) && asyncRequestReportResponseModel.ResultData?.RsCode == 2328) ? "InProgress":
                                        string.IsNullOrEmpty(trxKind)? "Unsuccess" : (isBatch && bankName!= "tourism") ? "Success" : finalTransactionStatus == TransactionState.Failed ? "Unsuccess" : finalTransactionStatus == TransactionState.VerifyPending ? "Success": Enum.GetName(typeof(TransactionState), finalTransactionStatus),
                    ErrorMessege =  isBatch ? null : finalTransactionStatus == TransactionState.Failed ? Consts.UnSuccessErrorMessage :
                              finalTransactionStatus == TransactionState.InProgress && !isValidClient ? Consts.InProgressErrorMessage : null,
                    TransactionCode = isBatch ? null : FillTransactionCode(finalTransactionStatus, isValidClient, transactionModel, resultModel),
                    TransactionDate = isBatch ? null : finalTransactionStatus != TransactionState.Success || !IsTransactionKindValid(transactionModel?.TransactionKind) ? null : transactionModel?.TransactionDate,
                    TransactionKind = string.IsNullOrEmpty(trxKind)? "UnKnown": trxKind,
                    Result = Result.Set(finalTransactionStatus, isValidClient, resultModel, asyncRequestReportResponseModel, isBatch)
                };
            }
                

        }

        private static string FillTransactionCode(TransactionState finalTransactionStatus, bool isValidClient, TransactionModel transactionModel = null, ResultModel resultModel = null)
        {
            var result = (finalTransactionStatus != TransactionState.Success  && !isValidClient)  || !IsTransactionKindValid(transactionModel.TransactionKind )  ? null :
           (resultModel != null && resultModel.ResultData != null && !string.IsNullOrEmpty(resultModel.ResultData?.TransactionCode)) ? resultModel.ResultData?.TransactionCode
           : transactionModel.TransactionCode;

            return result;
        }

        private static bool IsTransactionKindValid(TransactionKind? transactionKind)
        {
            if (transactionKind != ServiceBus.ApiGateway.Core.Business.Enums.TransactionKind.Paya &&
                transactionKind != ServiceBus.ApiGateway.Core.Business.Enums.TransactionKind.Satna &&
                transactionKind != ServiceBus.ApiGateway.Core.Business.Enums.TransactionKind.IssueDocument &&
                transactionKind != ServiceBus.ApiGateway.Core.Business.Enums.TransactionKind.CompleteSettlement)
                return false;
            else return true;
        }
    }

    public class Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IssuerMessage { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SatnaResult SatnaResult { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public PayaResult PayaResult { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DocumentNumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultSearchGroupPaya> SuccessBatchPaya { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<UnSuccessBatch> UnSuccessBatchPaya { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultSearchGroupIssueDocument> SuccessBatchIssueDocument { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<UnSuccessBatch> UnSuccessBatchIssueDocument { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultSearchGroupSatna> SuccessBatchSatna { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<UnSuccessBatch> UnSuccessBatchSatna { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<UnSuccessBatch> UnSuccessUnkownBatch { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? RsCode { get; set; }

        public static Result Set(TransactionState transactionStatus, bool isValdClient, ResultModel resultModel, AsyncRequestReportResponseModel asyncRequestReportResponseModel,bool isBatch)
        {
            if (transactionStatus == TransactionState.Failed || (transactionStatus == TransactionState.InProgress && !isValdClient && !isBatch)) return null;
            else
            {
                if (resultModel == null && resultModel?.ResultData == null && asyncRequestReportResponseModel == null) return null;
                else
                    if (resultModel?.ResultData?.Result != null)
                    return resultModel?.ResultData?.Result;
                else
                    return new Result()
                    {
                        UnSuccessUnkownBatch = asyncRequestReportResponseModel.ResultData?.ResultData?.Where(x=> !x.IsSuccess).Select(x =>
                        new UnSuccessBatch
                        {
                            IsSuccess = x.IsSuccess,
                            Message = x.Message,
                            RsCode = x.RsCode,
                            TransactionId = x.TransactionId
                        }
                        ).ToList()
                    };
            }
        }

    }
}

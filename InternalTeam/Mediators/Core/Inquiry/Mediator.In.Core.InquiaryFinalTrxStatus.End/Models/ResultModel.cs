using Mediator.In.Core.InquiaryFinalTrxStatus.End.Models.Responses;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.InquiaryFinalTrxStatus.End.Models
{
    public interface IResponseBody { }
    public class ResultModel : IResponseBody
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public static string Set(TransactionResultModel transactionModel,
            TransactionState transactionStatus, 
            bool isValidClient,
            ResultModel resultModel, 
            string transactionKind,
            AsyncRequestReportResponseModel asyncRequestReportResponseModel,string bankName)
        {
            if (transactionModel != null)
                return new ResultModel
                {
                    IsSuccess = transactionModel.IsSuccess,
                    Message = transactionModel.Message,
                    RsCode = transactionModel.RsCode,
                    ResultData = transactionModel.IsSuccess ? ResultDataModel.Set(transactionModel.ResultData, transactionStatus, isValidClient, resultModel, false, transactionKind, bankName) : null
                }.ToJson();
            else
                return new ResultModel
                {
                    IsSuccess = resultModel !=null? resultModel.IsSuccess: asyncRequestReportResponseModel.IsSuccess,
                    Message = resultModel != null ? resultModel.Message : asyncRequestReportResponseModel.Message,
                    RsCode = resultModel != null ? resultModel.RsCode: asyncRequestReportResponseModel.RsCode,
                    ResultData =  ResultDataModel.Set(null, transactionStatus, isValidClient, resultModel, true, transactionKind, bankName, asyncRequestReportResponseModel)
                }.ToJson();
        }
    }

}

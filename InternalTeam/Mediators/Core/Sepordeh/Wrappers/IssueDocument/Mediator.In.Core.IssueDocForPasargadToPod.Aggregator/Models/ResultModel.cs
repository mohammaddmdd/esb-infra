using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.IssueDocForPasargadToPod.Aggregator.Models
{
    //public class ResultModel
    //{
    //    public int RsCode { get; set; }

    //    public bool IsSuccess { get; set; }

    //    public string Message { get; set; }
    //    public string TransactionCode { get; set; }
    //    public string DocumentNumber { get; set; }
    //    public ResultDataModel ResultData { get; set; }

    //    public static string Create(ResultPodTransfer resultPodTransfer, ResultIssueDocument resultIssueDocument)
    //    {
    //        return new ResultModel
    //        {
    //            IsSuccess = resultPodTransfer.IsSuccess,
    //            RsCode = resultPodTransfer.RsCode,
    //            Message = resultPodTransfer.Message,
    //            TransactionCode = resultIssueDocument.IsSuccess? resultIssueDocument.TransactionCode:null,
    //            DocumentNumber = resultIssueDocument.IsSuccess ? resultIssueDocument.DocumentNumber:null,
    //           ResultData = ResultDataModel.Create(resultPodTransfer,resultIssueDocument)
    //        }.ToJson();
    //    }

    //}



    //public class ResultDataModel
    //{
    //    public ResultTransferTransaction TransferTransaction { get; set; }

    //    public string ReferenceNumber { get; set; }

    //    public int Count { get; set; }

    //    public string Ott { get; set; }
       

    //    public static ResultDataModel Create(ResultPodTransfer resultPodTransfer, ResultIssueDocument resultIssueDocument)
    //    {
    //        if (resultIssueDocument == null && resultPodTransfer == null)
    //            return null;
    //        return new ResultDataModel
    //        {
    //             TransferTransaction = resultPodTransfer.ResultData.TransferTransaction,
    //             ReferenceNumber = resultPodTransfer.ResultData.ReferenceNumber,
    //             //Count = resultPodTransfer.ResultData.Count,
    //             //Ott = resultPodTransfer.ResultData.Ott,
                
    //        };
    //    }
    //}
}

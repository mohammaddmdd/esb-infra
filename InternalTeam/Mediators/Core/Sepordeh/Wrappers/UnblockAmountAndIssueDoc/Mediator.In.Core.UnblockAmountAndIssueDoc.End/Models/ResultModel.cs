using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.UnblockAmountAndIssueDoc.End.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public static string Create(ResultDataModelIssueDocument resultDataModelIssueDocument
            , ResultDataModelUnblockDepositeAmount resultDataModelUnblockDepositeAmount)
        {
            return new ResultModel
            {
                IsSuccess = SuccessCondition(resultDataModelIssueDocument.RsCode, resultDataModelUnblockDepositeAmount.RsCode),
                Message = IsUnblockSuccessAndIssueDocUnSuccess(resultDataModelIssueDocument.RsCode, resultDataModelUnblockDepositeAmount.RsCode) ? resultDataModelIssueDocument.Message :
                IsIssueDocSuccessAndUnblockUnSuccess(resultDataModelIssueDocument.RsCode, resultDataModelUnblockDepositeAmount.RsCode) ? resultDataModelUnblockDepositeAmount.Message :
                SuccessCondition(resultDataModelIssueDocument.RsCode, resultDataModelUnblockDepositeAmount.RsCode) ? resultDataModelUnblockDepositeAmount.Message :
                resultDataModelIssueDocument.Message + " - " + resultDataModelUnblockDepositeAmount.Message,
                RsCode = IsUnblockSuccessAndIssueDocUnSuccess(resultDataModelIssueDocument.RsCode, resultDataModelUnblockDepositeAmount.RsCode) ? resultDataModelIssueDocument.RsCode :
                IsIssueDocSuccessAndUnblockUnSuccess(resultDataModelIssueDocument.RsCode, resultDataModelUnblockDepositeAmount.RsCode) ? resultDataModelUnblockDepositeAmount.RsCode :
                SuccessCondition(resultDataModelIssueDocument.RsCode, resultDataModelUnblockDepositeAmount.RsCode) ? 1 : 4523,
                ResultData = ResultDataModel.Create(resultDataModelIssueDocument, resultDataModelUnblockDepositeAmount)
            }.ToJson();
        }
        private static bool SuccessCondition(int issueDocRscode, int unblockRsCode)
        {
            return issueDocRscode == unblockRsCode && issueDocRscode == 1;
        }
        private static bool IsUnblockSuccessAndIssueDocUnSuccess(int issueDocRscode, int unblockRsCode)
        {
            return issueDocRscode != 1 && unblockRsCode == 1;
        }
        private static bool IsIssueDocSuccessAndUnblockUnSuccess(int issueDocRscode, int unblockRsCode)
        {
            return issueDocRscode == 1 && unblockRsCode != 1;
        }
    }
}

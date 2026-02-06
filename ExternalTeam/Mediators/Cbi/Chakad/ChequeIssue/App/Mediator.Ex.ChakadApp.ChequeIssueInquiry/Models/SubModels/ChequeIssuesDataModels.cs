using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.ChakadApp.ChequeIssueInquiry.Models.SubModels
{
    public class ChequeIssuesData
    {
        public string TransactionId { get; set; }
        public string ErrorCode { get; set; }
        public string RegisterTransactionDate { get; set; }
        public string TransactionDate { get; set; }
        public int? TransactionState { get; set; }
        public EsbResponseBody EsbResponseBody { get; set; }

        public static ChequeIssuesData Set(Response response)
        {
            if ((response is null) || (response.TransactionId ?? response.ErrorCode ?? response.RegisterTransactionDate ??
                                       response.TransactionDate ?? response.TransactionState ?? response.EsbResponseBody) is null)
                return null;

            return new ChequeIssuesData
            {
                TransactionId = response.TransactionId,
                ErrorCode = response.ErrorCode,
                RegisterTransactionDate = new PersianDateTimeHelper(response.RegisterTransactionDate).ToString("yyyy/MM/dd HH:mm:ss"),
                TransactionState = response.TransactionState,
                TransactionDate = new PersianDateTimeHelper(response.TransactionDate).ToString("yyyy/MM/dd HH:mm:ss"),
                EsbResponseBody = EsbResponseBody.Set(response.EsbResponseBody?.ToString().Trim('"').JsonDeserialize<EsbResponseBody>())
            };
        }
    }
}

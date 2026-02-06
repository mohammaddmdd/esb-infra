using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Bi.GetTransactionOfOrganizationBonCard.Models
{
    public class ResultData
    {
        public string TransactionDateTime { get; set; }
        public string CardNumber { get; set; }
        public string TransactionTypeCode { get; set; }
        public string Amount { get; set; }
        public string BankName { get; set; }
        public string TerminalId { get; set; }
        public string TransactionSequenceCounter { get; set; }
        public string ResultCode { get; set; }
        public string SecondCardNumber { get; set; }
        public string CardAccountInfo { get; set; }
        public string NetworkReferenceId { get; set; }
        public string LastPage { get; set; }
        public string TotalCount { get; set; }
        public string Page { get; set; }
        public string LineNumber { get; set; }
    }
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
                return null;

            return new ResultDataModel()
            {
                Result = responseModel.ResultData?.Result?.Select(x => new ResultData()
                {
                    TransactionDateTime = !string.IsNullOrEmpty(x.TransactionDateTime) ?
                    DateTime.Parse(x.TransactionDateTime).GetShamsiDateString().AddSlashToDateString() + " " + DateTime.Parse(x.TransactionDateTime).ToString("hh:mm:ss") : null,
                    CardNumber = x.CardNumber,
                    TransactionTypeCode = x.TransactionTypeCode,
                    Amount = x.Amount,
                    BankName = x.BankName,
                    TerminalId = x.TerminalId,
                    CardAccountInfo = x.CardAccountInfo,
                    ResultCode = x.ResultCode,
                    SecondCardNumber = x.SecondCardNumber,
                    TransactionSequenceCounter = x.TransactionSequenceCounter,
                    NetworkReferenceId = x.NetworkReferenceId,
                    LastPage = x.LastPage,
                    TotalCount = x.TotalCount,
                    Page = x.Page,
                    LineNumber = x.LineNumber
                }).ToList()
            };
        }
    }
}



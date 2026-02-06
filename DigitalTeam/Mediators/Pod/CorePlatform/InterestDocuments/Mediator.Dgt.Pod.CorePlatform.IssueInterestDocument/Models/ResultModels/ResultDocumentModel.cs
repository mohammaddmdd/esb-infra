using Mediator.Dgt.Pod.CorePlatform.IssueInterestDocument.Helpers;
using Mediator.Dgt.Pod.CorePlatform.IssueInterestDocument.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.IssueInterestDocument.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.IssueInterestDocument.Models.ResultModels
{
    public class ResultDocument
    {
        public string Description { get; set; }

        public string IssuanceDate { get; set; }

        public string Number { get; set; }

        public List<ResultDocumentItem> DocumentItems { get; set; }

        public ResultCurrency Currency { get; set; }

        public string BranchCode { get; set; }

        public string TransactionNumber { get; set; }

        public static ResultDocument Create(ResponseDocument data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultDocument()
            {
                Description = data.Description,
                BranchCode = data.BranchCode,
                Number = data.Number,
                TransactionNumber = data.TxNumber,
                Currency = ResultCurrency.Create(data.Currency),
                DocumentItems = data.DocumentItems?.Select(ResultDocumentItem.Create).ToList(),
                IssuanceDate = data.IssuanceDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger)
            };
        }
    }
}
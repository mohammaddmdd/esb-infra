using Mediator.Dgt.Pod.CorePlatform.CancelShaparakIssueDocument.Helpers;
using Mediator.Dgt.Pod.CorePlatform.CancelShaparakIssueDocument.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.CancelShaparakIssueDocument.Shared;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Dgt.Pod.CorePlatform.CancelShaparakIssueDocument.Models.ResultModels
{
    public class ResultIssueDocument
    {
        public string Description { get; set; }

        public string IssuanceDate { get; set; }

        public string Number { get; set; }

        public List<ResultDocumentItem> DocumentItem { get; set; }

        public ResultCurrency Currency { get; set; }

        public string BranchCode { get; set; }

        public string TransactionNumber { get; set; }

        public static ResultIssueDocument Create(ResponseCancelIssueDocument data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultIssueDocument()
            {
                Description = data.Description,
                IssuanceDate = data.IssuanceDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                Number = data.Number,
                DocumentItem = data.DocumentItemSrvs?.Select(ResultDocumentItem.Create).ToList(),
                Currency = ResultCurrency.Create(data.Currency),
                BranchCode = data.BranchCode,
                TransactionNumber = data.TxNumber
            };
        }
    }
}

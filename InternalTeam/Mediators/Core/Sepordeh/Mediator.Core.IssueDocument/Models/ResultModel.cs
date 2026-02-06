using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;

namespace Mediator.Core.IssueDocument.Models
{
    public class ResultModel
    {
        public static string Create(Message message, string transactionId, string transactionCode = null, bool showDocumentNumber = false, string documentNumber = null)
        {
            var transactionDate = DateTime.Now.GetShamsiDateString().AddSlashToDateString() + " - " + DateTime.Now.ToString("hh:mm:ss");
            return showDocumentNumber ?
                 ResultDataModelIncludeDocNum.Create(message, transactionId, transactionDate, transactionCode, documentNumber) :
                 ResultDataModel.Create(message, transactionId, transactionDate, transactionCode);
        }
    }
}
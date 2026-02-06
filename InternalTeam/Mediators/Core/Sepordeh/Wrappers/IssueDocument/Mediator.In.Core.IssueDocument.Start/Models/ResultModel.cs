using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.IssueDocument.Start.Models
{
    public class ResultModel
    {
        public static string Create(string message, int rsCod, bool isSuccess,string transactionId, string transactionCode = null, bool showDocumentNumber = false, string documentNumber = null)
        {
            var transactionDate = DateTime.Now.GetShamsiDateString().AddSlashToDateString() + " - " + DateTime.Now.ToString("hh:mm:ss");
            return showDocumentNumber ?
                 ResultDataModelIncludeDocNum.Create(message, rsCod, isSuccess, transactionId, transactionDate, transactionCode, documentNumber) :
                 ResultDataModel.Create(message, rsCod, isSuccess, transactionId, transactionDate, transactionCode);
        }
        public static string CreateValidationError(ResponseModel response,InputRequestModel inputRequest)
        {
            return ResultDataModel.CreateValidationError(response, inputRequest);
        }
    }
}

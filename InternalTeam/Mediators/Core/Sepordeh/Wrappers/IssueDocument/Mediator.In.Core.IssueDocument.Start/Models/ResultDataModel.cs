using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.IssueDocument.Start.Models
{
    public interface IResponseBody { }
    public class ResultDataModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string Transactiondate { get; set; }
        public string TransactionId { get; set; }
        public string TransactionCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ErrorItem> ErrorList { get; set; }


        public static string Create(string message, int rsCode, bool isSuccess, string transactionId, string transactionDate, string transactionCode = null)
        {
            return new ResultDataModel
            {
                IsSuccess = isSuccess,
                Transactiondate = transactionDate,
                RsCode = rsCode,
                Message = message,
                TransactionId = transactionId,
                TransactionCode = transactionCode
            }.ToJson();
        }

        public static string CreateValidationError(ResponseModel response, InputRequestModel inputRequest)
        {
            if (response != null && response.ErrorList.Any())
            {
                int creditorIndex = inputRequest.DocumentItem.FindIndex(x => x.IsDeptor == false || x.IsDebtor == false);
                int debtorIndex = inputRequest.DocumentItem.FindIndex(x => x.IsDeptor == true || x.IsDebtor == true); 
                Dictionary<string, string> paramName = new Dictionary<string, string>
                {
                    { "FirstName",$"DocumentItem[{creditorIndex}].TransactionFirstName"},
                    { "LastName",$"DocumentItem[{creditorIndex}].TransactionLastName"},
                    { "DestinationToolId",$"DocumentItem[{creditorIndex}].AccountNumber"},
                    { "SourceDepositNumber",$"DocumentItem[{debtorIndex}].AccountNumber"},
                    { "SourceIban",$"DocumentItem[{debtorIndex}].AccountNumber"},
                    { "TransactionId","TransactionId"},
                };

                foreach (ErrorItem errorItem in response.ErrorList)
                {
                    errorItem.ParamName = paramName[errorItem.ParamName];
                    errorItem.ParamPath = paramName[errorItem.ParamPath];
                }
            }
            return new DigitalResultDataModel
            {
                IsSuccess = response.IsSuccess,
                RsCode = response.RsCode,
                Message = response.Message,
                ErrorList = response.ErrorList,
            }.ToJson();
        }
    }

    public class ResultDataModelIncludeDocNum : ResultDataModel
    {
        public string DocumentNumber { get; set; }
        public static string Create(string message, int rsCode, bool isSuccess, string transactionId, string transactionDate, string transactionCode = null, string documentNumber = null)
        {
            return new ResultDataModelIncludeDocNum
            {
                IsSuccess = isSuccess,
                Transactiondate = transactionDate,
                RsCode = rsCode,
                Message = message,
                TransactionId = transactionId,
                TransactionCode = transactionCode,
                DocumentNumber = documentNumber
            }.ToJson();
        }
    }
    public class DigitalResultDataModel : IResponseBody
    {
        public bool IsSuccess { get; set; } 
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Transactiondate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionId { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ErrorItem> ErrorList { get; set; }
    }
}



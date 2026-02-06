using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.IssueDocForPasargadToPod.Aggregator.Models
{
   
    public class ResultIssueInterest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public IssueInterestResultData ResultData { get; set; }

       
    }
    public class IssueInterestResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public List<ResultDocument> Documents { get; set; }

     
    }
    public class IssueInterestResultCurrency
    {
        public string Name { get; set; }

        public string Code { get; set; }

      
    }
    public class ResultDocumentItem
    {
        public long? Id { get; set; }

        public string AccountNumber { get; set; }

        public string DepositAccountNumber { get; set; }

        public string AccountName { get; set; }

        public decimal? Amount { get; set; }

        public bool? Debtor { get; set; }

        public string Description { get; set; }

        public decimal? WithdrawableAccountAmount { get; set; }

        
    }
    public class ResultDocument
    {
        public string Description { get; set; }

        public string IssuanceDate { get; set; }

        public string Number { get; set; }

        public List<ResultDocumentItem> DocumentItems { get; set; }

        public IssueInterestResultCurrency Currency { get; set; }

        public string BranchCode { get; set; }

        public string TxNumber { get; set; }

       
    }
}

using System.Collections.Generic;

namespace Mediator.Ex.TaxPayer.BankTransactionRequest.Models.SubModels
{
    public class DataInputRequest
    {
        public long? Id { get; set; }
       
        public string FromDate { get; set; }

        public string ToDate { get; set; }

        public string NationalId { get; set; }

        public string NameFamily { get; set; }

        public string PersonType { get; set; }
               
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public object Data { get; set; }

        public long? TotalCount { get; set; }        

        public List<DescriptionResult> DescriptionResults { get; set; }
    }
}

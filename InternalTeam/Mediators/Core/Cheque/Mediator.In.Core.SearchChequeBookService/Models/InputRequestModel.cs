namespace Mediator.In.Core.SearchChequeBookService.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string CommittedDepositNumber { get; set; }
        public string CustomerNumber { get; set; }
        public string IssuerBranchCode { get; set; }
        public int? NumOfCheques { get; set; }
        public string FromIssueDate { get; set; }
        public string ToIssueDate { get; set; }
        public int? ChequeBookType { get; set; }
        public int? State { get; set; }
        public int? MaxResult { get; set; }
        public int? FirstResult { get; set; }
    }
}
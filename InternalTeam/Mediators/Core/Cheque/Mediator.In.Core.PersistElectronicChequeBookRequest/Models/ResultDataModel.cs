namespace Mediator.In.Core.PersistElectronicChequeBookRequest.Models
{
    public class ResultData
    {
        public string CoreRequestId { get; set; }
        public string BankCode { get; set; }
        public string BranchCode { get; set; }
        public string Iban { get; set; }
        public int PageCount { get; set; }
        public List<string> AccountOwners { get; set; }
        public List<string> Signers { get; set; }
        public string RequestDateTime { get; set; }

        public static ResultData Set(Response response)
        {
            if (response == null)
                return null;

            return new ResultData
            {
                CoreRequestId = response.CoreRequestId,
                BankCode = response.BankCode,
                BranchCode = response.BranchCode,
                Iban = response.Iban,
                PageCount = response.PageCount,
                AccountOwners = response.AccountOwners.String,
                Signers = response.Signers.String,
                RequestDateTime = response.RequestDateTime,
            };
        }
    }
}

using System.Collections.Generic;

namespace Mediator.Dgt.Core.Cheque.PersistPodElectronicChequeBook.Models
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

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                BankCode = response.BankCode,
                BranchCode = response.BranchCode,
                CoreRequestId = response.CoreRequestId,
                Iban = response.Iban,
                PageCount = response.PageCount,
                RequestDateTime = response.RequestDateTime,
                Signers = response.Signers?.String,
                AccountOwners = response.AccountOwners?.String
            };
        }
    }
}
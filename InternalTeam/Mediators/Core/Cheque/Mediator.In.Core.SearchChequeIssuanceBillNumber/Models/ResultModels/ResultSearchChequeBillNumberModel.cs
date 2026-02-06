using Mediator.In.Core.SearchChequeIssuanceBillNumber.Helpers;
using Mediator.In.Core.SearchChequeIssuanceBillNumber.Models.ResponseModels;

namespace Mediator.In.Core.SearchChequeIssuanceBillNumber.Models.ResultModels
{
    public class ResultSearchChequeBillNumber
    {
        public bool? Certified { get; set; }

        public string ChequeNumber { get; set; }

        public string IssuerBankCode { get; set; }

        public string TransactionCode { get; set; }

        public string DepositBillNumber { get; set; }

        public string CurrentBranch { get; set; }

        public static ResultSearchChequeBillNumber Create(ResponseApiChequeIssuanceRequestDepositBillNumberVO data)
        {
            if (data == null)
                return null;

            return new ResultSearchChequeBillNumber()
            {
                Certified = data.Certified.ToNullableBool(),
                ChequeNumber = data.ChequeNumber,
                CurrentBranch = data.CurrentBranch,
                DepositBillNumber = data.DepositBillNumber,
                IssuerBankCode = data.IssuerBankCode,
                TransactionCode = data.TransactionCode
            };
        }
    }
}
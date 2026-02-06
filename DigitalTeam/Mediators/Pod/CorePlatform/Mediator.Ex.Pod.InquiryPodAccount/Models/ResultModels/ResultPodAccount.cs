using Mediator.Ex.Pod.InquiryPodAccount.Models.ResponseModels;

namespace Mediator.Ex.Pod.InquiryPodAccount.Models.ResultModels
{
    public class ResultPodAccount
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserId { get; set; }
        public string Sheba { get; set; }
        public string DepositNumber { get; set; }
        public string CardNumber { get; set; }
        public string CellphoneNumber { get; set; }
        public string NationalCode { get; set; }
        public string PasargadCustomerNumber { get; set; }
        public string AccountState { get; set; }
        public string DepositAccountNumber { get; set; }
        public string DepositAccountNumberName { get; set; }
        public bool? Withdrawable { get; set; }
        public bool? Depositable { get; set; }
        public string BranchCode { get; set; }
        public string RequestUUId { get; set; }

        public static ResultPodAccount Create(ResponsePodAccount podAccount)
        {
            if (podAccount == null)
                return null;

            return new ResultPodAccount()
            {
                FirstName = podAccount.FirstName,
                LastName = podAccount.LastName,
                UserId = podAccount.UserId,
                Sheba = podAccount.Sheba,
                DepositNumber = podAccount.DepositNumber,
                CardNumber = podAccount.CardNumber,
                CellphoneNumber = podAccount.CellphoneNumber,
                NationalCode = podAccount.NationalCode,
                PasargadCustomerNumber = podAccount.PasargadCustomerNumber,
                AccountState = podAccount.AccountState,
                DepositAccountNumber = podAccount.DepositAccountNumber,
                DepositAccountNumberName = podAccount.DepositAccountNumberName,
                Withdrawable = podAccount.Withdrawable,
                Depositable = podAccount.Depositable,
                BranchCode = podAccount.BranchCode,
                RequestUUId = podAccount.RequestUUId,
            };
        }
    }
}

using System.Collections.Generic;

namespace Mediator.Ex.Dgt.Ahkam.AccountInquiry.Result.Models
{
    public class PodResultInquiryPodDeposit
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public long? UserId { get; set; }
        public string Iban { get; set; }
        public string DepositNumber { get; set; }
        public string CardNumber { get; set; }
        public string CellphoneNumber { get; set; }
        public string PersonCode { get; set; }
        public string PasargadCustomerNumber { get; set; }
        public string AccountState { get; set; }
        public string CurrencyCode { get; set; }
        public int? DepositType { get; set; }
        public decimal? Amount { get; set; }
        public string DepositAccountNumber { get; set; }
        public decimal? WithdrawableAmount { get; set; }
        public List<PodResultOwner> Owners { get; set; }
    }
}
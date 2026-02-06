using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Models.Pod
{
    public class PodResultInquiryPodDepositTest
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
        public decimal? WithdrawableAmount { get; set; }
        public List<PodResultOwnerTest> Owners { get; set; }
    }
}

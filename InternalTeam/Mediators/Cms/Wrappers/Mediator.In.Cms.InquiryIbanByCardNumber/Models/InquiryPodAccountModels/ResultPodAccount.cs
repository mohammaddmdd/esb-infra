using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Cms.InquiryIbanByCardNumber.Models.InquiryPodAccountModels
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
    }
}

using System.Collections.Generic;

namespace Mediator.Ex.In.Core.GetAccountInfoLight.Models.SubModels
{
    public class GetAccountInfoLightResultData
    {
        public string AccountNum { get; set; }

        public string AccountTitle { get; set; }

        public string IsRial { get; set; }

        public string IsReal { get; set; }

        public string Iban { get; set; }

        public string CreateDate { get; set; }

        public string LastChangeDate { get; set; }

        public decimal? BesAmount { get; set; }

        public decimal? BedAmount { get; set; }

        public decimal? BlockAmount { get; set; }

        public string BlockDate { get; set; }

        public string CreateBranchCode { get; set; }

        public decimal? ActualAmount { get; set; }

        public decimal? AvailableAmount { get; set; }

        public string AvailableAmountForBlock { get; set; }

        public string TrusteeBranchCode { get; set; }

        public string FollowCode { get; set; }

        public AccountType AccountType { get; set; }

        public AccountStatus AccountStatus { get; set; }

        public AccountOwnershipType AccountOwnershipType { get; set; }

        public List<Customer> CustomerList { get; set; }

        public List<CustomerPortion> CustomerPortions { get; set; }

        public AccountTypeVO AccountCustomerType { get; set; }

        public AccountTypeVO AccountHaveSupportType { get; set; }
    }
}

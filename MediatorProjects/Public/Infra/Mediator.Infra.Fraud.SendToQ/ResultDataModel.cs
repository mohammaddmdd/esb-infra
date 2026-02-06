using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Infra.Fraud.SendToQ
{
    public class ResultDataModel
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
    public class AccountTypeVO
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }
    }


    public class Customer
    {
        public string CustomerType { get; set; }
        public string CustomerId { get; set; }
        public string Cid { get; set; }
        public string State { get; set; }

        //real customer specific properties
        public string NationalCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string IsSecondary { get; set; }

        //legal customer specific properties
        public string NationalId { get; set; }

        public string Name { get; set; }
        public ActivityStatus ActivityStatus { get; set; }

    }

    public class ActivityStatus
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string Status { get; set; }

    }
    public class AccountType
    {
        public int? Code { get; set; }
        public string Description { get; set; }
        public string TreeRoot { get; set; }
        public string Name { get; set; }
    }

    public class AccountStatus
    {
        public int? Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class AccountOwnershipType
    {
        public int? Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class CustomerPortion
    {
        public string CustomerNumber { get; set; }
        public int Portion { get; set; }
    }
}

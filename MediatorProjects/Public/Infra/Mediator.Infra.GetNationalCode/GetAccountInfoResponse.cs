using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Infra.GetNationalCode
{
    public class ParentEsbResponse<T>
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<EsbResponse<T>> ResultData { get; set; } 
    }

    public class EsbResponse<T>
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public T ResultData { get; set; }
    }


    public class PodServiceResponse
    {
        public string ReferenceNumber { get; set; }
        public int Count { get; set; }
        public string Ott { get; set; }
        public ResultPodAccount PodAccount { get; set; }
    }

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

    public class GetAccountInfoResponse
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

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetAccountInfolight.Models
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
        public static ResultDataModel Create(ResponseModel responseModel)
        {

            if (responseModel == null)
                return null;

            return new ResultDataModel
            {
                AccountNum = responseModel.AccNum,
                AccountTitle = responseModel.AccTitle,
                IsRial = responseModel.IsRial,
                IsReal = responseModel.IsReal,
                Iban = responseModel.Iban,
                CreateDate = responseModel.CreateDate,
                LastChangeDate = responseModel.LastChangeDate,
                BlockDate = responseModel.BlockDate,
                TrusteeBranchCode = responseModel.TrusteeBranchCode,
                FollowCode = responseModel.FollowCode,
                CreateBranchCode = responseModel.CreateBranchCode,
                BesAmount = responseModel.BesAmount.ToSafeDecimal(),
                BedAmount = responseModel.BedAmount.ToSafeDecimal(),
                BlockAmount = responseModel.BlockAmount.ToSafeDecimal(),
                AvailableAmount = responseModel.AvailableAmount.ToSafeDecimal(),
                ActualAmount = responseModel.ActualAmount.ToSafeDecimal(),
                AvailableAmountForBlock = responseModel.AvailableAmountForBlock,
                AccountOwnershipType = new Models.AccountOwnershipType()
                {
                    Code = responseModel.AccountOwnershipType?.Code.ToSafeInt(),
                    Name = responseModel.AccountOwnershipType?.Name,
                    Description = responseModel.AccountOwnershipType?.Description
                },
                AccountStatus = new Models.AccountStatus
                {
                    Code = responseModel.AccountStatus?.Code.ToSafeInt(),
                    Name = responseModel.AccountStatus?.Name,
                    Description = responseModel.AccountStatus?.Description
                },
                AccountType = new Models.AccountType
                {
                    Code = responseModel.AccountType?.Code.ToSafeInt(),
                    Description = responseModel.AccountType?.Description,
                    TreeRoot = responseModel.AccountType?.TreeRoot,
                    Name = responseModel.AccountType?.Name
                },
                CustomerList = GetCustomers(responseModel?.CustomerList),
                CustomerPortions = GetCustomerPortions(responseModel?.CustomerPortionVOList),
                AccountCustomerType = new Models.AccountTypeVO
                {
                    Code = responseModel.AccountCustomerTypeVO?.Code,
                    Name = responseModel.AccountCustomerTypeVO?.Name,
                    Description = responseModel.AccountCustomerTypeVO?.Description
                },
                AccountHaveSupportType = new Models.AccountTypeVO
                {
                    Code = responseModel.AccountHaveSupportType?.Code,
                    Name = responseModel.AccountHaveSupportType?.Name,
                    Description = responseModel.AccountHaveSupportType?.Description
                }
            };
        }

        private static List<CustomerPortion> GetCustomerPortions(CustomerPortionVOList customerPortionVOList)
        {

            return customerPortionVOList?.CustomerPortionVOs?.Select(x => new CustomerPortion
            {
                CustomerNumber = x.CustomerNumber,
                Portion = x.Portion.ToSafeInt()
            }).ToList();
        }

        private static List<Customer> GetCustomers(CustomerList customerList)
        {
            var customers = new List<Customer>();

            if (customerList != null && (bool)customerList?.SearchEsbLegalCustomerVO.Any())
                customerList?.SearchEsbLegalCustomerVO.ForEach(item => customers.Add(GetCustomer(item)));

            if (customerList != null && (bool)customerList?.SearchEsbRealCustomerVO.Any())
                customerList?.SearchEsbRealCustomerVO.ForEach(item => customers.Add(GetCustomer(item)));
            return customers;
        }

        public static Customer GetCustomer(CustomerVO customer)
        {
            var responseCustomer = new Customer
            {
                CustomerId = customer.Cid,
                Cid = customer.Cid,
            };

            if (customer is SearchEsbRealCustomerVO realCustomer)
            {
                responseCustomer.CustomerType = realCustomer.CustomerType;
                responseCustomer.NationalCode = realCustomer.NationalCode;
                responseCustomer.FirstName = realCustomer.FirstName;
                responseCustomer.LastName = realCustomer.LastName;
                responseCustomer.IsSecondary = realCustomer.IsSecondary;
                responseCustomer.State = realCustomer.LiveStatus;
            }

            else if (customer is SearchEsbLegalCustomerVO legalCustomer)
            {
                responseCustomer.NationalId = legalCustomer.NationalId;
                responseCustomer.Name = legalCustomer.Name;
                responseCustomer.State = legalCustomer.CheckActivityStatus;
                responseCustomer.CustomerType = legalCustomer.CustomerType;
                responseCustomer.ActivityStatus = new Models.ActivityStatus
                {
                    Code = legalCustomer?.ActivityStatusCode,
                    Name = legalCustomer?.ActivityStatusName,
                    Status = legalCustomer?.CheckActivityStatus
                };
            }

            return responseCustomer;
        }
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

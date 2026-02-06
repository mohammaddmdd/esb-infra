using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Core.GetCustomerAccountLightList.Models
{
    public class ResultDataModel
    {
        public string AccountNumber { get; set; }
        public string Iban { get; set; }
        public AccountType AccountType { get; set; }
        public string CreateDate { get; set; }
        public AccountStatus AccountStatus { get; set; }
        public string LastChangeDate { get; set; }
        public string ActualAmount { get; set; }
        public string AvailableAmount { get; set; }
        public string BesAmount { get; set; }
        public string BedAmount { get; set; }
        public string BlockAmount { get; set; }
        public string BlockDate { get; set; }
        public string StampCount { get; set; }
        public string SignCount { get; set; }
        public string SignDescription { get; set; }
        public AccountOwnershipType AccountOwnershipType { get; set; }
        public AccountCustomerTypeVO AccountCustomerType { get; set; }
        public string CreateBranchCode { get; set; }
        public AccountHaveSupportType AccountHaveSupportType { get; set; }
        public RightOfWithdrawalType RightOfWithdrawalType { get; set; }
        public string TrusteeBranchCode { get; set; }
        public string OldAccountTypeNumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AccountTitle { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AvailableAmountForBlock { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CreateBranchName { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TrusteeBranchName { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IsoCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CurrencyName { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsMainCustomer { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string FollowCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<WithdrawToolsLight> WithdrawTools { get; set; }


        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]

        public List<CustomerPortion> CustomerProtionList { get; set; }


        public bool IsCoworkerDeposit { get; set; }
        public bool CanViewCoworkerDepositByCurrentUser { get; set; }


        public static List<ResultDataModel> Create(CustomerAccountsLightVO response)
        {
            if (response == null)
            {
                return null;
            }

            return response?.AccountLightList?.AccountLightVO?.Select(x => new ResultDataModel
            {
                AccountNumber = x?.AccNum,
                Iban = x?.Iban,
                AccountType = x?.AccountType,
                CreateDate = x?.CreateDate,
                AccountStatus = x?.AccountStatus,
                LastChangeDate = x?.LastChangeDate,
                ActualAmount = x?.ActualAmount,
                AvailableAmount = x?.AvailableAmount,
                BesAmount = x?.BesAmount,
                BedAmount = x?.BedAmount,
                BlockAmount = x?.BlockAmount,
                BlockDate = x?.BlockDate,
                StampCount = x?.StampCount,
                SignCount = x?.SignCount,
                SignDescription = x?.SignDescription,
                AccountOwnershipType = x?.AccountOwnershipType,
                CreateBranchCode = x?.CreateBranchCode,
                AccountHaveSupportType = x?.AccountHaveSupportType,
                RightOfWithdrawalType = x?.RightOfWithdrawalType,
                TrusteeBranchCode = x?.TrusteeBranchCode,
                AccountCustomerType = x?.AccountCustomerTypeVO,
                AccountTitle = x?.AccTitle,
                AvailableAmountForBlock = x?.AvailableAmountForBlock,
                CreateBranchName = x?.CreateBranchName,
                TrusteeBranchName = x?.TrusteeBranchName,
                IsoCode = x?.IsoCode,
                CurrencyName = x?.CurrencyName,
                IsMainCustomer = x?.IsMainCustomer,
                FollowCode = x?.FollowCode,
                WithdrawTools = x?.WithdrawToolsLightVO?.WithdrawToolsLight,
                OldAccountTypeNumber = x?.OtherValues?.GetValue("oldAccountTypeNumber"),
                CustomerProtionList = (x?.CustomerPortionVO?.CustomerPortion.Any() ?? false) ? x?.CustomerPortionVO?.CustomerPortion : null,
                IsCoworkerDeposit = x.IsCoworkerDeposit, 
                CanViewCoworkerDepositByCurrentUser= x.CanViewCoworkerDepositByCurrentUser
            }).ToList();
        }

        public static List<SimplifyResultDataModel> CreateSimplifyMoldel(CustomerAccountsLightVO response)
        {
            if (response == null)
            {
                return null;
            }

            return response?.AccountLightList?.AccountLightVO?.Select(x => new SimplifyResultDataModel
            {
                AccountNumber = x?.AccNum,
                Iban = x?.Iban,
                AccountStatus = x?.AccountStatus,
                IsoCode = x?.IsoCode,
                CurrencyName = x?.CurrencyName,
            }).ToList();
        }
    }

    public class SimplifyResultDataModel
    {
        public string AccountNumber { get; set; }
        public string Iban { get; set; }
        public AccountStatus AccountStatus { get; set; }
        public string IsoCode { get; set; }
        public string CurrencyName { get; set; }
    }
}

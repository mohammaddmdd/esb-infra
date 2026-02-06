using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GetDepositBalanceInfo.Models
{
    public class ResultDataModel
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultData> Result { get; set; }


        public static ResultDataModel Create(ResponseModel responseModel)
        {

            if (responseModel == null || responseModel.DepositBalanceInfos == null || !responseModel.DepositBalanceInfos.DepositBalanceInfoDTO.Any())
                return null;

            return new ResultDataModel
            {
                Result = responseModel?.DepositBalanceInfos?.DepositBalanceInfoDTO?
              .Select(item => new ResultData
              {
                  Name = item?.Name,
                  Family = item?.Family,
                  NationalId = item?.NationalId,
                  CommercialId = item?.CommercialId,
                  ForeignNationalId = item?.ForeignNationalId,
                  CustomerAddress = item?.CustomerAddress,
                  CustomerPostcode = item?.CustomerPostcode,
                  CustomerMobile = item?.CustomerMobile,
                  AccountBalance = item?.AccountBalance,
                  BalanceDateTime = item?.BalanceDateTime,
                  Iban = item?.Iban,
                  BankCode = item?.BankCode,
                  BankName = item?.BankName,
                  BranchCode = item?.BranchCode,
                  BranchAddress = item?.BranchAddress,
                  IsCurrencyAccount = item?.IsCurrencyAccount,
                  CurrencyUnit = item?.CurrencyUnit,
                  CurrencyRate = item?.CurrencyRate,
                  CurrencyAccountBalance = item?.CurrencyAccountBalance,
                  PersonType = item?.PersonType,
                  AccountType = item?.AccountType,
                  ContributionPercent = item?.ContributionPercent,
              }).ToList()
            };
        }
    }

    public class ResultData
    {
        public string Name { get; set; }
        public string Family { get; set; }
        public string NationalId { get; set; }
        public string CommercialId { get; set; }
        public string ForeignNationalId { get; set; }
        public string CustomerAddress { get; set; }
        public string CustomerPostcode { get; set; }
        public string CustomerMobile { get; set; }
        public string AccountBalance { get; set; }
        public string BalanceDateTime { get; set; }
        public string Iban { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string BranchCode { get; set; }
        public string BranchAddress { get; set; }
        public string IsCurrencyAccount { get; set; }
        public string CurrencyUnit { get; set; }
        public string CurrencyRate { get; set; }
        public string CurrencyAccountBalance { get; set; }
        public string PersonType { get; set; }
        public string AccountType { get; set; }
        public string ContributionPercent { get; set; }

    }
}


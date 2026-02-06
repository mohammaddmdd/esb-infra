using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.TaxPayer.AccountBalanceRequest.Models.SubModels
{
    public class RspResponse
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

    public class RspResult
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("family")]
        public string Family { get; set; }

        [JsonProperty("nationalId")]
        public string NationalId { get; set; }

        [JsonProperty("commercialId")]
        public string CommercialId { get; set; }

        [JsonProperty("foreignNationalId")]
        public string ForeignNationalId { get; set; }

        [JsonProperty("customerAddress")]
        public string CustomerAddress { get; set; }

        [JsonProperty("customerPostcode")]
        public string CustomerPostcode { get; set; }

        [JsonProperty("customerMobile")]
        public string CustomerMobile { get; set; }

        [JsonProperty("accountBalance")]
        public decimal AccountBalance { get; set; }

        [JsonProperty("balanceDateTime")]
        public string BalanceDateTime { get; set; }

        [JsonProperty("iban")]
        public string Iban { get; set; }

        [JsonProperty("bankCode")]
        public string BankCode { get; set; }

        [JsonProperty("bankName")]
        public string BankName { get; set; }

        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }

        [JsonProperty("branchAddress")]
        public string BranchAddress { get; set; }

        [JsonProperty("isCurrencyAccount")]
        public int IsCurrencyAccount { get; set; }

        [JsonProperty("currencyUnit")]
        public string CurrencyUnit { get; set; }

        [JsonProperty("currencyRate")]
        public int CurrencyRate { get; set; }

        [JsonProperty("currencyAccountBalance")]
        public decimal CurrencyAccountBalance { get; set; }

        [JsonProperty("personType")]
        public int PersonType { get; set; }

        [JsonProperty("accountType")]
        public string AccountType { get; set; }

        [JsonProperty("contributionPercent")]
        public string ContributionPercent { get; set; }

        public static RspResult Set(RspResponse response)
        {
            if(response is null)
                return null;

            return new RspResult
            {
                Name = !string.IsNullOrWhiteSpace(response.Name) ? response.Name : string.Empty ,
                Family = !string.IsNullOrWhiteSpace(response.Family) ? response.Family : string.Empty ,
                NationalId = !string.IsNullOrWhiteSpace(response.NationalId) ? response.NationalId : string.Empty ,
                CommercialId = !string.IsNullOrWhiteSpace(response.CommercialId) ? response.CommercialId : string.Empty ,
                ForeignNationalId = !string.IsNullOrWhiteSpace(response.ForeignNationalId) ? response.ForeignNationalId : string.Empty ,
                CustomerAddress = !string.IsNullOrWhiteSpace(response.CustomerAddress) ? response.CustomerAddress : string.Empty ,
                CustomerPostcode = !string.IsNullOrWhiteSpace(response.CustomerPostcode) ? response.CustomerPostcode : string.Empty ,
                CustomerMobile = !string.IsNullOrWhiteSpace(response.CustomerMobile) ? response.CustomerMobile : string.Empty ,
                AccountBalance = !string.IsNullOrWhiteSpace(response.AccountBalance) ? response.AccountBalance.ToSafeDecimal() : 0,
                BalanceDateTime = !string.IsNullOrWhiteSpace(response.BalanceDateTime) ? response.BalanceDateTime : string.Empty ,
                Iban = !string.IsNullOrWhiteSpace(response.Iban) ? response.Iban : string.Empty ,
                BankCode = !string.IsNullOrWhiteSpace(response.BankCode) ? response.BankCode : string.Empty ,
                BankName = !string.IsNullOrWhiteSpace(response.BankName) ? response.BankName : string.Empty ,
                BranchCode = !string.IsNullOrWhiteSpace(response.BranchCode) ? response.BranchCode : string.Empty ,
                BranchAddress = !string.IsNullOrWhiteSpace(response.BranchAddress) ? response.BranchAddress : string.Empty ,
                IsCurrencyAccount = !string.IsNullOrWhiteSpace(response.IsCurrencyAccount) ? response.IsCurrencyAccount.ToSafeInt() : 0,
                CurrencyUnit = !string.IsNullOrWhiteSpace(response.CurrencyUnit) ? response.CurrencyUnit : string.Empty ,
                CurrencyRate = !string.IsNullOrWhiteSpace(response.CurrencyRate) ? response.CurrencyRate.ToSafeInt() : 0 ,
                CurrencyAccountBalance = !string.IsNullOrWhiteSpace(response.CurrencyAccountBalance) ? response.CurrencyAccountBalance.ToSafeDecimal() : 0,
                PersonType = !string.IsNullOrWhiteSpace(response.PersonType) ? response.PersonType.ToSafeInt() : 0,
                AccountType = !string.IsNullOrWhiteSpace(response.AccountType) ? response.AccountType : string.Empty ,
                ContributionPercent = !string.IsNullOrWhiteSpace(response.ContributionPercent) ? response.ContributionPercent : string.Empty 
            };
        }
    }
}

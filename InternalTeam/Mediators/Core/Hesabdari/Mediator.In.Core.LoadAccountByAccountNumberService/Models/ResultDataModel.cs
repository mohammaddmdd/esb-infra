using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.LoadAccountByAccountNumberService.Models
{
    public class ResultDataModel
    {
        public string AccountNumber { get; set; }
        public string Id { get; set; }
        public string Amount { get; set; }
        public string Title { get; set; }
        public string MinAmount { get; set; }
        public string MaxAmount { get; set; }
        public string BaseCurrencyAmount { get; set; }
        public string DebtorAmount { get; set; }
        public string CreditorAmount { get; set; }
        public string OpeningDate { get; set; }
        public string LastBuildDateTime { get; set; }
        public string LastSettleDateTime { get; set; }
        public string StatusName { get; set; }
        public string StatusCode { get; set; }
        public Topic Topic { get; set; }
        public Branch Branch { get; set; }
        public Currency Currency { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                AccountNumber = responseModel.AccountNumber,
                Id = responseModel.Id,
                Amount = responseModel.Amount,
                Title = responseModel.Title,
                MinAmount = responseModel.MinAmount,
                MaxAmount = responseModel.MaxAmount,
                BaseCurrencyAmount = responseModel.BaseCurrencyAmount,
                DebtorAmount = responseModel.DebtorAmount,
                CreditorAmount = responseModel.CreditorAmount,
                OpeningDate = responseModel.OpeningDate,
                LastBuildDateTime = responseModel.LastBuildDateTime,
                LastSettleDateTime = responseModel.LastSettleDateTime,
                StatusName = responseModel.StatusName,
                StatusCode = responseModel.StatusCode,
                Topic = new Topic
                {
                    Id = responseModel.TopicVO?.Id,
                    Title = responseModel.TopicVO?.Title,
                    Code = responseModel.TopicVO?.Code,
                    TypeCode = responseModel.TopicVO?.TypeCode,
                    TypeName = responseModel.TopicVO?.TypeName,
                    NumOfOpennableAccountsCode = responseModel.TopicVO?.NumOfOpennableAccountsCode,
                    NumOfOpennableAccountsName = responseModel.TopicVO?.NumOfOpennableAccountsName,
                    PermanentOrTemporaryCode = responseModel.TopicVO?.PermanentOrTemporaryCode,
                    PermanentOrTemporaryName = responseModel.TopicVO?.PermanentOrTemporaryName,
                    UnderLineOrOverLineCode = responseModel.TopicVO?.UnderLineOrOverLineCode,
                    UnderLineOrOverLineName = responseModel.TopicVO?.UnderLineOrOverLineName,
                    HasOppositeAccount = responseModel.TopicVO?.HasOppositeAccount.ToSafeBool(),
                    IsDebtor = responseModel.TopicVO?.IsDebtor.ToSafeBool()
                },
                Branch = new Branch
                {
                    Id = responseModel.BranchVO?.Id,
                    Code = responseModel.BranchVO?.Code,
                    Name = responseModel.BranchVO?.Name,
                    SamCode = responseModel.BranchVO?.SamCode,
                    GlobalCode = responseModel.BranchVO?.GlobalCode,
                    BankCode = responseModel.BranchVO?.BankCode,
                    BankName = responseModel.BranchVO?.BankName
                },
                Currency = new Currency
                {
                    Id = responseModel.CurrencyVO?.Id,
                    CentralBankCode = responseModel.CurrencyVO?.CentralBankCode,
                    Name = responseModel.CurrencyVO?.Name,
                    GlobalCode = responseModel.CurrencyVO?.GlobalCode,
                    ForeignName = responseModel.CurrencyVO?.ForeignName,
                    SwiftCode = responseModel.CurrencyVO?.SwiftCode,
                    IsoCode = responseModel.CurrencyVO?.IsoCode
                }
            };
        }
    }

    public class Topic
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Code { get; set; }
        public string TypeCode { get; set; }
        public string TypeName { get; set; }
        public string NumOfOpennableAccountsCode { get; set; }
        public string NumOfOpennableAccountsName { get; set; }
        public string PermanentOrTemporaryCode { get; set; }
        public string PermanentOrTemporaryName { get; set; }
        public string UnderLineOrOverLineCode { get; set; }
        public string UnderLineOrOverLineName { get; set; }
        public bool? HasOppositeAccount { get; set; }
        public bool? IsDebtor { get; set; }
    }

    public class Branch
    {
        public string Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string SamCode { get; set; }
        public string GlobalCode { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
    }

    public class Currency
    {
        public string Id { get; set; }
        public string CentralBankCode { get; set; }
        public string Name { get; set; }
        public string GlobalCode { get; set; }
        public string ForeignName { get; set; }
        public string SwiftCode { get; set; }
        public string IsoCode { get; set; }
    }
}

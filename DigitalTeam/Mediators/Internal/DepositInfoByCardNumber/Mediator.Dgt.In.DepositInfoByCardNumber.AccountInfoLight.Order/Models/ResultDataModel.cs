using Mediator.Dgt.In.DepositInfoByCardNumber.AccountInfoLight.Order.Models.ResultModels;

namespace Mediator.Dgt.In.DepositInfoByCardNumber.AccountInfoLight.Order.Models
{
    public class ResultData
    {
        public string CustomerFullName { get; set; }
        public string CardState { get; set; }
        public string MainAccountNumber { get; set; }
        public string AccountType { get; set; }
        public string NationalCode { get; set; }
        public string Address { get; set; }
        public string Mobile { get; set; }
        public string CardType { get; set; }
        public List<ResultSubAccountNumber> SubAccountNumbers { get; set; }
        public string CardOwnerCustomerNumber { get; set; }
        public string CardHolderCustomerNumber { get; set; }
        public string IssueDate { get; set; }
        public string ExpireDate { get; set; }
        public string CreditLimit { get; set; }
        public string OpenToBuy { get; set; }
        public bool IsSupplementary { get; set; }
        public string BranchName { get; set; }
        public string BranchCode { get; set; }
        public string Pin2State { get; set; }
        public string Pin2ValidationType { get; set; }
        public string CardGroupName { get; set; }
        public string CardServiceProfileDesc { get; set; }
        public string PasswordRetriedCount { get; set; }
        public string ChangeStateCauseDesc { get; set; }
        public string FeeProfileName { get; set; }
        public string PhysicalCardState { get; set; }
        public string CardOwnerFullName { get; set; }
        public string Cvv2 { get; set; }
        public bool HasPinBlock { get; set; }
        public int Pin1State { get; set; }
        public int Pin1ValidationType { get; set; }
        public int CardGroupCode { get; set; }
    }
}

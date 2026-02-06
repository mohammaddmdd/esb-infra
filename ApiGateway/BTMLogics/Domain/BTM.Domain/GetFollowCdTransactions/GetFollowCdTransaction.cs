using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.GetFollowCdTransactions
{
    public class GetFollowCdTransaction : BaseTransactionModel
    {
        public string ErrorCode { get; set; }
        public string NationalCd { get; set; }
        public string LegalId { get; set; }
        public string ShahabCd { get; set; }
        public string BankCode { get; set; }
        public string AccountType { get; set; }
        public string ShebaId { get; set; }
        public string AccountNature { get; set; }
        public string AccountState { get; set; }
        public string OpenDate { get; set; }
        public string DepositType { get; set; }
        public string FollowCodeRequest { get; set; }
        public string FollowCodeResponse { get; set; }
    }
}

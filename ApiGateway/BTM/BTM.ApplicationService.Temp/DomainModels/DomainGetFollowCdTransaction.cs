namespace BTM.ApplicationService.Temp.DomainModels
{
    public class DomainGetFollowCdTransaction
    {
        public bool IsSuccess { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }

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
        public string EndPointAddress { get; set; }
    }
}

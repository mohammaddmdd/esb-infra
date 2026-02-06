namespace BTM.ApplicationService.Temp.DomainModels
{
    public class DomainWalletTransaction
    {
        public string RequestNo { get; set; }

        public string HostKey { get; set; }

        public string WalletAccountNumber { get; set; }       

        public string TargetWalletAccountNo { get; set; }

        public string Amount { get; set; }

        public string Description { get; set; }        

        public bool IsSuccess { get; set; }

        public string ErrorCode { get; set; }

        public string Message { get; set; }

        public string EndPointAddress { get; set; }
    }
}

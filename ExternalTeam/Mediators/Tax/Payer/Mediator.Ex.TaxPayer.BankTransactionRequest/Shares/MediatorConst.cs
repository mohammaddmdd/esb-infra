namespace Mediator.Ex.TaxPayer.BankTransactionRequest.Shares
{
    public class MediatorConst
    {
        public const string JsonContentType = "application/json";
        public const string DbKind = "Ex-TaxPayer-DbKind";

        public const string ExpireTime = "Ex-TaxPayer-RedisExpireTime";
        public const string ConnectionName = "Ex-TaxPayer-ConnectionName";
        public const string TimeOutCommand = "Ex-TaxPayer-TimeOutCommand";
        public const string MaxRetryCountExecute = "Ex-TaxPayer-MaxRetryCountExecute";
        public const string IsSingleton = "Ex-TaxPayer-ESBTrustConnectionIsSingleton";
        public const string DisableDbCall = "Ex-TaxPayerS-DisableDbCall";
        public const string BankReqResult = "TaxPayerBankReqResult";
        public const string InvalidPackageData = "InvalidPackageData";
        public const string NationalCodesResult = "NationalCodesResult";
    }
}

namespace Mediator.Ex.SmsNotifStatus.Inquiry.Shares
{
    public class MediatorConst
    {
        public const string RedisKey = "SmsNotifStatus";
        public const string MobileNumber = "MobileNumber";
        public const string DbKind = "Ex-SmsNotifStatus-DbKind";
        public const string JsonContentType = "application/json";
        public const string ExpireTime = "Ex-SmsNotifStatus-RedisExpireTime";
        public const string ConnectionName = "Ex-SmsNotifStatus-ConnectionName";
        public const string TimeOutCommand = "Ex-SmsNotifStatus-TimeOutCommand";
        public const string MaxRetryCountExecute = "Ex-SmsNotifStatus-MaxRetryCountExecute";
        public const string IsSingleton = "Ex-SmsNotifStatus-ESBTrustConnectionIsSingleton"; 
        public const string DisableDbCall = "Ex-SmsNotifStatus-DisableDbCall";
        public const string HandelException = "SendSmsNotifStatusHandelException";
    }
}

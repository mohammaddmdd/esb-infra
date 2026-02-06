
namespace Mediator.Ex.In.InquiryIbanReceiveCbi.Shares
{
    public class MediatorConst
    {
        public const string RedisKey = "IbanV2";
        public const string BankIds = "BankIds";
        public const string BankBicCode = "BankBicCode";
        public const string JsonContentType = "application/json";
        public const string UseCache = "Ex-GetIbanInquiryV2-UseCache";
        public const string RedisExpireTime = "Ex-GetIbanInquiryV2-RedisExpireHours";
        public const string AccountStatusCodes = "Ex-GetIbanInquiryV2-AccountStatusCodes";
    }
}
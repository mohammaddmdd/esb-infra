
namespace Mediator.CentralBankServices.InquiryIbanV1.Result.Shared
{
    public class MediatorConst
    {
        public const string XmlContentType = "text/xml;charset=UTF-8";
        public const string RedisKey = "IbanV1";
        public const string ExpireTime = "Ex-GetIbanInquiryV1-RedisExpireHours";
        public const string AccountStatus = "Ex-GetIbanInquiryV1-AccountStatusCode";
    }
}

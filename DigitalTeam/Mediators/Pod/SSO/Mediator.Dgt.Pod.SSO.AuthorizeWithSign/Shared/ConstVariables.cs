namespace Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Shared
{
    public class ConstVariables
    {
        public const string ContentTypeUrlEncoded = "application/x-www-form-urlencoded";

        public const string ContentTypeApplicationJson = "application/json";

        public const string PrefixRequest = "REQUEST";

        public const string PrefixResponse = "RESPONSE";

        public const string RequiredParameterError = "RequiredParameterIsNotEntered";

        public const string PropertyTimestamp = "Timestamp";

        public const string KeyId = "AuthorizeWithSign-KeyId";

        public static string CacheKey = "PodSsoAuthorizeWithSign";

        public static string HandShakeKeyId = "HandShakeKeyId";

        public static string DotinToken = "DotinToken";

        public static string RedisLockKey = "PodSsoAuthorizeWithSignRedisLockKey";

        public const string PodSsoSource = "DgtPodSSOSourceNew";
    }
}
namespace Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Shared
{
    public class Settings
    {
        #region ApiOptions

        public const string SocialType = "Dgt-PodSSOAuthorizeWithSign-SocialType";

        public const string AcceptLanguage = "Dgt-PodSSOAuthorizeWithSign-AcceptLanguage";

        public const string PrivateKey = "Dgt-PodSSOAuthorizeWithSign-PrivateKey";

        #endregion

        #region StaticValues

        public const string DuplicateCodes = "AuthorizeWithSignDuplicateCodes";

        public const string PayloadPartOne = "AuthorizeWithSignPayloadPartOne";

        public const string PayloadPartTwo = "AuthorizeWithSignPayloadPartTwo";

        public const string SignatureHeaders = "AuthorizeWithSignSignatureHeaders";

        public const string ResponseType = "AuthorizeWithSignResponseType";

        public const string EnableRedis = "AuthorizeWithSignEnableRedis";

        public const string DifferenceOnExpires = "Dgt-PodSSOAuthorizeWithSign-DifferenceOnExpires";

        public const string CacheLimitSize = "Dgt-PodSSOAuthorizeWithSign-CacheLimitSize";

        #endregion
    }
}
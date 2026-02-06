
namespace Mediator.Dgt.Pod.SSO.SignInWithSign.Shared
{
    internal class Settings
    {
        #region ApiOptions

        public const string HeaderKeyId = "Dgt-PodSSOSignInWithSign-KeyId";

        public const string HeaderTimestamp = "Dgt-PodSSOSignInWithSign-Timestamp";

        public const string HeaderIdentity = "Dgt-PodSSOSignInWithSign-Identity";

        public const string PrivateKey = "Dgt-PodSSOSignInWithSign-PrivateKey";

        public const string AcceptLanguage = "Dgt-PodSSOSignInWithSign-AcceptLanguage";

        public const string PodTokenModule = "Dgt-PodSSOSignInWithSign-PodTokenModule";

        public const string DgtClientId = "PodDgtClientId";

        public const string IpgClientId = "PodIpgClientId";

        #endregion

        #region StaticValues

        public const string DuplicateCode = "SignInWithSignDuplicateCodes";

        #endregion
    }
}
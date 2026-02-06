
namespace Mediator.Ex.PodIpg.HandShake.Shared
{
    internal class Settings
    {
        #region ApiOptions

        public const string DgtClientId = "PodDgtClientId";

        public const string IpgClientId = "PodIpgClientId";

        public const string DgtToken = "PodDgtToken";

        public const string IpgToken = "PodIpgToken";

        public const string CacheLimitSize = "Dgt-PodIpgHandShake-CacheLimitSize";

        public const string DifferenceOnExpiresInWithPod = "Dgt-PodIpgHandShake-DifferenceOnExpiresInWithPod";

        public const string PodTokenModule = "Dgt-PodIpgHandShake-PodTokenModule";

        public const string DeviceClientIp = "PodIpg-HandShake-DeviceClientIp";

        #endregion

        #region StaticValues

        public const string HandShakeHasRedis = "Dgt-PodIpgHandShake-HasRedis";

        public const string DuplicateCode = "HandShakeDuplicateCodes";

        #endregion
    }
}
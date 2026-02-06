namespace Mediator.Ex.Wallet.WalletAuthenticateTrust.Shared
{
    public class WalletATConst
    {
        public const string ApplicationJson = "application/json";
        public const string TextPlain = "text/plain";

        public const string ResourceName = "Wallet";
        public const string Bearer = "Ex-Wallet-Bearer";

        public const string HostKeyConfig = "Ex-Wallet-HostKey";
        public const string HostSignatureConfig = "Ex-Wallet-HostSignature";
        public const string TokenWalletExpireTimeConfig = "Ex-Wallet-TokenExpireTime";
        public const string AcceptVersionConfig = "Ex-Wallet-AcceptVersion";

        public const string HostKeyName = "HostKey";
        public const string HostSignatureName = "HostSignature";
        public const string AcceptVersion = "Accept-Version";

        public const string RedisLockKeyExtraName = "RedisLockKeyName";
        public const string RedisTokenKeyExtraName = "RedisTokenKeyName";

        public const string TokenWalletName = "TokenWallet";
        public const string TokenWalletLockKey = "TokenWalletLock";

        public const string WalletLock = "WalletLock";
    }
}

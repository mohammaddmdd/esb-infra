namespace Mediator.Ex.Nix.Post.GetAddressByPostCodeV02.Shared
{
    public static class MediatorConst
    {
        public const string Source = "Post";
        public const string Headers = "Headers";
        public const string UserKey = "USER_KEY";
        public const string UseCache = "UseCache";
        public const string TraceId = "x-trace-id";
        public const string Token = "X_Authorization";        
        public const string BundleIdKey = "bundle-id";
        public const string ExpireTime = "ExpireTime";
        public const string PostToken = "NixPostToken";
        public const string ContentType = "Content-type";
        public const string Authorization = "Authorization";
        public const string CacheDateTime = "CacheDateTime";
        public const string JsonContentType = "application/json"; 
        public const string SuccessCodes = "Ex-Gsb-SuccessCodes";
        public const string CachedPostalCodes = "CachedPostalCodes";
        public const string SuccessRscodes = "Ex-Nix-SuccessRscodes";
        public const string GsbAuthUserName = "GsbServiceAuthUserName";
        public const string GsbAuthPassword = "GsbServiceAuthPassword";
        public const string GetTokenMediator = "Mediator.Ex.Nix.Post.GetToken";
        public const string UserKeyValue = "Ex-NixPost-GetAddressByPostCodeV02-UserKey";
        public const string IsUseCache = "Ex-NixPost-GetAddessByPostCodeVer02-UseCache";
        public const string BundleIdValue = "Ex-NixPost-GetAddressByPostCodeV02-BundleId";
        public const string RedisExpireTime = "Ex-NixPost-GetAddessByPostCodeVer02-RedisExpireTime";
    }
}

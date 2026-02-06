namespace Mediator.Proxy.Military.Dispatch.Shared
{
    public static class MediatorConst
    {        
        public const string JsonContentType = "application/json";

        public const string SitaadAddress = "SitaadMilitary/VazifeGetLastConscriptStatus";
        public const string AfraAddress = "Afra/GetLastConscriptStatusV3";
        public const string DgtAddress = "PodPodium/ExternalGetLastConscriptStatus";
               
        public const string ExceptionPayloadClass = "Ex-Military-ExceptionPayloadClass";
        public const string ExceptionPayloadValue = "ix.dispatcher.commons.ExceptionPayload";

        public const string SuccessPayloadClass = "Ex-Military-SuccessPayloadClass";
        public const string SuccessPayloadValue = "ix.microserver.naja.messages.VazifeIsQualifiedResponse";

        public const string ConfigExceptionCode = "Ex-Military-ExceptionCode";
        public const string SetExpiration = "Ex-Military-SetExpiration";
        public const string ExceptionCodeValue = "ix.system.error";
        public const string InvalidInputExceptionCode = "vazife.invalid.national.id";
        
        public const string ConfigExceptionMessage = "Ex-Military-ExceptionMessage";
        public const string ExceptionMessageValue = "system error";
        public const string InvalidInputExceptionMessage = "National ID is invalid";

        public const string SuccessType = "Ex-Military-SuccessType";
        public const string ExceptionType = "Ex-Military-ExceptionType";

        public const string NationalCode = "NationalCode";
        public const string BankName = "BankName";

        public const string UseCache = "Ex-Military-UseCache";
        public const string CacheKey = "Military";
        public const string ExpireTime = "Ex-Military-ExpireTime";
        public const string FromCache = "FromCache";
        public const string True = "true";
    }

    public static class MilitaryType
    {
        public const string Ordinary = "ORDINARY";
        public const string Exception = "EXCEPTION";
    }
}

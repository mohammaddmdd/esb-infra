namespace Mediator.Ex.Pod.PodTransfer.Models.Shared
{
    public class SharedVariables
    {
        public static readonly string Token = "_token_";

        public static readonly string TokenIssuer = "_token_issuer_";

        public static readonly string KeyAddTransactionOnDb = "AddTransactionOnDb";

        public static readonly string ThirdPartySourceName = "PodIpg";

        public static readonly string HasRetry = "HasRetry";

        public static readonly string OutputDateTimeFormat = "yyyy/MM/dd HH:mm:ss.fff";

        public const string ContentTypeTextPlain = "text/plain";

        public const string ContentTypeApplicationJson = "application/json";

        public const string ContentTypeUrlEncoded = "application/x-www-form-urlencoded";

        public const string MediatorExceptionCheckInputTrxIdOrBTM = "CheckInputTrxIdOrBTM";

        public const string TransactionId = "TransactionId";
    }
}
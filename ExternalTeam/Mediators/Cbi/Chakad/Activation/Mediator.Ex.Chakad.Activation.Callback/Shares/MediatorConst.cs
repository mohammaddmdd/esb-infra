namespace Mediator.Ex.Chakad.Activation.Callback.Shares
{
    public static class MediatorConst
    {
        public const string Request = "REQUEST";
        public const string DateFormat = "yyyyMMddHHmmss";
        public const string SignHeader = "Ex-Chakad-SignHeader";
        public const string SignFooter = "Ex-Chakad-SignFooter";
        public const string JsonContentType = "application/json";
        public const string ActivationQueryString = "ChakadActivation=";
        public const string RedisKey = "ChakadCustomerActivationRedisKey";
        public const string ActivationMediatorName = "MEDIATOR.EX.CHAKAD.ACTIVATION";
    }
}

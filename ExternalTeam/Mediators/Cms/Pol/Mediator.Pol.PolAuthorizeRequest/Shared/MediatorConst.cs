namespace Mediator.Pol.PolAuthorizeRequest
{
    public static class MediatorConst
    {
        public const string Username = "CMSHttpUsername";
        public const string Password = "CMSHttpPassword";
        public const string IsQueueRequest = "Ex-Pol-IsQueueRequest";
        public const string ConnectionName = "Ex-Pol-QueueConnectionName";
        public const string WriteQueue = "Ex-Pol-WriteQueue";
        public const string ReadQueue = "Ex-Pol-ReadQueue";
        public const string QueueUsername = "Ex-Pol-QueueUsername";
        public const string QueuePassword = "Ex-Pol-QueuePassword";

        public const string DateTimeFormat = "yyyy-MM-ddTHH:mm:ss";
        public const string JsonContentType = "application/json";
        public const string TextPlainContentType = "text/plain";

        public const string EntranceDateTime = "RequestEntranceDateTime";
        public const string TimeDifference = "PolUseTimeDifference";

        public const string GregorianDateTime = "GregorianDateTime";
        public const string SolarDateTime = "SolarDateTime";

        #region Headers

        public const string GregorianTime = "x-ip-date-time-gregorian";
        public const string SolarTime = "x-ip-date-time-solar";
        public const string MessageType = "x-message-type";
        public const string MessageVersion = "x-message-version";
        public const string MessageId = "x-message-id";

        public const string MessageIdMessage = "x-message-id header is not set";
        public const string MessageTypeMessage = "x-message-type header is not set";
        public const string SolarTimeMessage = "x-ip-date-time-solar header is not set";
        public const string GregorianTimeMessage = "x-ip-date-time-gregorian header is not set";
        public const string MessageVersionMessage = "x-message-version header is not set";

        #endregion
    }
}

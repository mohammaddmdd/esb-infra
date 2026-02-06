namespace Mediator.Pol.PolPain001
{
    public static class MediatorConst
    {
        public const string Username = "CMSHttpUsername";
        public const string Password = "CMSHttpPassword";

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
        public const string DebtorBic = "x-debtor-bic";
        public const string CreditorBic = "x-creditor-bic";
        public const string MessageId = "x-message-id";

        public const string MessageIdMessage = "x-message-id header is not set";
        public const string CreditorBicMessage = "x-creditor-bic header is not set";
        public const string DebtorBicMessage = "x-debtor-bic header is not set";
        public const string MessageTypeMessage = "x-message-type header is not set";
        public const string SolarTimeMessage = "x-ip-date-time-solar header is not set";
        public const string GregorianTimeMessage = "x-ip-date-time-gregorian header is not set";
        #endregion
    }
}

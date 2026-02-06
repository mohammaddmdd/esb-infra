namespace Mediator.Dgt.Esb.Ach.ChangeContractSettlementEnability.Shared
{
    internal class Settings
    {
        #region ApiOptions

        public const string QueuePassword = "ESB-ACH-QueuePassword";
        public const string QueueUsername = "ESB-ACH-QueueUsername";
        public const string ConnectionName = "ESB-ACH-QueueConnectionName";
        public const string WriteQueue = "ESB-ACH-SettlementContract-WriteQueue";
        public const string ReadQueue = "ESB-ACH-SettlementContract-ReadQueue";
        public const string QueueTimeout = "ACH-SettlementContract-TimeOut";
        
        #endregion

    }
}

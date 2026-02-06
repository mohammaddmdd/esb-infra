namespace Mediator.ModernBanking.TransferRuleAccess
{
    public class Response
    {
        public string Action { get; set; }

        public Transfer SourceTransfer { get; set; }

        public Transfer DestTransfer { get; set; }

        public string TransferAmount { get; set; }

        public string PeriodKind { get; set; }

        public string TransferKind { get; set; }

        public string CeilingLimitationType { get; set; }

        public string Currency { get; set; }
    }

    public class Transfer
    {
        public string Type { get; set; }

        public string Value { get; set; }
    }
}

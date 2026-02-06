namespace Fanap.IPG.Common.InfoObject.Ocp
{
    public class OcpPagePodViewModel
    {
        public string UserId { get; set; }
        public string FullName { get; set; }
    }

    public class OcpPageViewModel
    {
        public string CustomerID { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerName { get; set; }
        public string CreditAmountRemaining { get; set; }
        public string DepositeNumberShortTerm { get; set; }
        public string OcpPrimaryAmount { get; set; }

        public string ButtonSelectorToCallAfterTimeout { get; set; }
        public string TimesoutInMinutes { get; set; }
        public string TimerHtmlElementId { get; set; }

        
    }
}

namespace Fanap.IPG.Common.Models.Payment
{
    public class CardInfoInputModel : BaseTransaction
    {
        public string DestinationCardNumber { get; set; }
        public string ClientUserAgent { get; set; }
        public string ClientDeviceId { get; set; }
        public string ClientPlatform { get; set; }
        public string ClientMobileNumber { get; set; }
    }
}

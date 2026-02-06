namespace Mediator.In.Edgham.Kowsar.InstallmentPayment.Models
{
    public class ProviderRequestModel
    {
        public string uid { get; set; }
        public string bankName { get; set; }
        public string totalAmountPaid { get; set; }
        public string contractNum { get; set; }
        public string numberOfInstallmentPaid { get; set; }
        public string userName { get; set; }
        public string branchCode { get; set; }
        public string ip { get; set; }
    }
}

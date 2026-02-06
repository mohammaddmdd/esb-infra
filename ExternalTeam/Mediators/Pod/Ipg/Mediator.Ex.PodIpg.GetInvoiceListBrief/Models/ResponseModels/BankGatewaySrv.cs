namespace Mediator.Ex.PodIpg.GetInvoiceListBrief.Models.ResponseModels
{
    public class BankGatewaySrv
    {
        public long? Id { get; set; }

        public string Type { get; set; }

        public string MerchantCode { get; set; }

        public string TerminalCode { get; set; }
    }
}

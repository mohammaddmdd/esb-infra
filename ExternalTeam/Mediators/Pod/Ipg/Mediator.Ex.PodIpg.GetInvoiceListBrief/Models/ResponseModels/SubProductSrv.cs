namespace Mediator.Ex.PodIpg.GetInvoiceListBrief.Models.ResponseModels
{
    public class SubProductSrv
    {
        public long? Id { get; set; }

        public ImageInfoSrv PreviewInfo { get; set; }

        public decimal? AvailableCount { get; set; }

        public decimal? Price { get; set; }

        public decimal? Discount { get; set; }

        public AttributeValueSrv AttributeValues { get; set; }
    }
}

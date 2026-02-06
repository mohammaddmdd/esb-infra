namespace Mediator.Ex.PodIpg.GetInvoiceListBrief.Models.ResponseModels
{
    public class BusinessSoftSrv
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string Image { get; set; }

        public long? NumOfProducts { get; set; }
        //public int? NumOfProducts { get; set; }

        public string Sheba { get; set; }

        public string Phone { get; set; }

        public string ServiceCallName { get; set; }

        public string SsoId { get; set; }

        public ImageInfoSrv ImageInfo { get; set; }

        public RateSrv Rate { get; set; }
    }
}

namespace Mediator.Ex.PodIpg.GetInvoiceListBrief.Models.ResponseModels
{
    public class GuildSrv
    {
        public long? Id { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public ImageInfoSrv ImageInfo { get; set; }

        public bool? Selected { get; set; }
    }
}

namespace Mediator.Ex.PodIpg.GetInvoiceListBrief.Models.ResponseModels
{
    public class UserSrv
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string SsoId { get; set; }

        public long? SsoIssuerCode { get; set; }
        //public int? SsoIssuerCode { get; set; }
        public string ProfileImage { get; set; }
    }
}

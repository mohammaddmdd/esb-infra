namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResultModels
{
    public class BusinessSoftSrv
    {
        public long? Id { get; set; }
        public string Name { get; set; }
        public BusinessImageInfoSrv ImageInfo { get; set; }
        public string Image { get; set; }
        public long? NumOfProducts { get; set; }
        public RateSrv Rate { get; set; }
        public string Sheba { get; set; }
        public string Phone { get; set; }
        public string ServiceCallName { get; set; }
        public string SsoId { get; set; }
    }

    public class LoanGrantorBusinessSoftSrv : BusinessSoftSrv
    {
        public static LoanGrantorBusinessSoftSrv Set(ResponseResultModels.LoanGrantorBusinessSoftSrv businessSoftSrv)
        {
            if (businessSoftSrv == null)
                return null;

            return new LoanGrantorBusinessSoftSrv()
            {
                Id = businessSoftSrv.Id,
                Name = businessSoftSrv.Name,
                Image = businessSoftSrv.Image,
                ImageInfo = BusinessImageInfoSrv.Set(businessSoftSrv.ImageInfo),
                NumOfProducts = businessSoftSrv.NumOfProducts,
                ServiceCallName = businessSoftSrv.ServiceCallName,
                Phone = businessSoftSrv.Phone,
                Rate = RateSrv.Set(businessSoftSrv.Rate),
                Sheba = businessSoftSrv.Sheba,
                SsoId = businessSoftSrv.SsoId
            };
        }
    }

    public class PermittedBusinessSoftSrv : BusinessSoftSrv
    {
        public static PermittedBusinessSoftSrv Set(ResponseResultModels.PermittedBusinessSoftSrv businessSoftSrv)
        {
            if (businessSoftSrv == null)
                return null;

            return new PermittedBusinessSoftSrv()
            {
                Id = businessSoftSrv.Id,
                Name = businessSoftSrv.Name,
                Image = businessSoftSrv.Image,
                ImageInfo = BusinessImageInfoSrv.Set(businessSoftSrv.ImageInfo),
                NumOfProducts = businessSoftSrv.NumOfProducts,
                ServiceCallName = businessSoftSrv.ServiceCallName,
                Phone = businessSoftSrv.Phone,
                Rate = RateSrv.Set(businessSoftSrv.Rate),
                Sheba = businessSoftSrv.Sheba,
                SsoId = businessSoftSrv.SsoId
            };
        }
    }

    public class ProductShortBusinessSoftSrv : BusinessSoftSrv
    {
        public static ProductShortBusinessSoftSrv Set(ResponseResultModels.ProductShortBusinessSoftSrv businessSoftSrv)
        {
            if (businessSoftSrv == null)
                return null;

            return new ProductShortBusinessSoftSrv()
            {
                Id = businessSoftSrv.Id,
                Name = businessSoftSrv.Name,
                Image = businessSoftSrv.Image,
                ImageInfo = BusinessImageInfoSrv.Set(businessSoftSrv.ImageInfo),
                NumOfProducts = businessSoftSrv.NumOfProducts,
                ServiceCallName = businessSoftSrv.ServiceCallName,
                Phone = businessSoftSrv.Phone,
                Rate = RateSrv.Set(businessSoftSrv.Rate),
                Sheba = businessSoftSrv.Sheba,
                SsoId = businessSoftSrv.SsoId
            };
        }
    }

    #region RateSrv

    public class RateSrv
    {
        public decimal? MyRate { get; set; }
        public decimal? Rate { get; set; }
        public long? RateCount { get; set; }

        public static RateSrv Set(ResponseResultModels.RateSrv rateSrv)
        {
            if (rateSrv == null)
                return null;

            return new RateSrv()
            {
                MyRate = rateSrv.MyRate,
                Rate = rateSrv.Rate,
                RateCount = rateSrv.RateCount
            };
        }
    }

    #endregion
}

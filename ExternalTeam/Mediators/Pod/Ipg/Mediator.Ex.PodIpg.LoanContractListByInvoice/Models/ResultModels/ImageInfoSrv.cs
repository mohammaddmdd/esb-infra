namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResultModels
{
    public class ImageInfoSrv
    {
        public long? Id { get; set; }
        public string Name { get; set; }
        public string HashCode { get; set; }
        public string Description { get; set; }
        public long? ActualWidth { get; set; }
        public long? ActualHeight { get; set; }
        public long? Width { get; set; }
        public long? Height { get; set; }
    }

    public class GuildImageInfoSrv : ImageInfoSrv
    {
        public static GuildImageInfoSrv Set(ResponseResultModels.GuildImageInfoSrv imageInfoSrv)
        {
            if (imageInfoSrv == null)
                return null;

            return new GuildImageInfoSrv()
            {
                Id = imageInfoSrv.Id,
                Name = imageInfoSrv.Name,
                Description = imageInfoSrv.Description,
                HashCode = imageInfoSrv.HashCode,
                ActualHeight = imageInfoSrv.ActualHeight,
                ActualWidth = imageInfoSrv.ActualWidth,
                Height = imageInfoSrv.Height,
                Width = imageInfoSrv.Width
            };
        }
    }

    public class BusinessImageInfoSrv : ImageInfoSrv
    {
        public static BusinessImageInfoSrv Set(ResponseResultModels.BusinessImageInfoSrv imageInfoSrv)
        {
            if (imageInfoSrv == null)
                return null;

            return new BusinessImageInfoSrv()
            {
                Id = imageInfoSrv.Id,
                Name = imageInfoSrv.Name,
                Description = imageInfoSrv.Description,
                HashCode = imageInfoSrv.HashCode,
                ActualHeight = imageInfoSrv.ActualHeight,
                ActualWidth = imageInfoSrv.ActualWidth,
                Height = imageInfoSrv.Height,
                Width = imageInfoSrv.Width
            };
        }
    }
}

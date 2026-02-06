using Mediator.Ex.PodIpg.ApplyVoucher.Models.ResponseModels;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Models.ResultModels
{
    public class ResultBusiness
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public ResultImageInfo ImageInfo { get; set; }

        public string Image { get; set; }

        public long? NumOfProducts { get; set; }

        public ResultRate Rate { get; set; }

        public string Sheba { get; set; }

        public string Phone { get; set; }

        public string ServiceCallName { get; set; }

        public string SsoId { get; set; }

        public static ResultBusiness Create(ResponseBusiness data)
        {
            if (data == null)
                return null;
            return new ResultBusiness()
            {
                Id = data.Id,
                Image = data.Image,
                ImageInfo = ResultImageInfo.Create(data.ImageInfo),
                Name = data.Name,
                NumOfProducts = data.NumOfProducts,
                Phone = data.Phone,
                Sheba = data.Sheba,
                SsoId = data.SsoId,
                ServiceCallName = data.ServiceCallName,
                Rate = ResultRate.Create(data.Rate),
            };
        }
    }
}

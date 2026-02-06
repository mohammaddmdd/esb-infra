using Mediator.Ex.PodIpg.LoanPlanList.Models.ResponseResultModels;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.LoanPlanList.Models.ResultModels
{
    public class BusinessSoftSrvResult
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public ImageInfoSrvResult ImageInfo { get; set; }

        public string Image { get; set; }

        public long? NumOfProducts { get; set; }

        public RateSrvResult Rate { get; set; }

        public string Sheba { get; set; }

        public string Phone { get; set; }

        public string ServiceCallName { get; set; }

        public string SsoId { get; set; }

        public static BusinessSoftSrvResult Set(BusinessSoftSrv response)
        {
            if (response == null)
                return null;

            return new BusinessSoftSrvResult
            {
                Id = response.Id,
                Name = response.Name,
                ImageInfo = ImageInfoSrvResult.Set(response.ImageInfo),
                Image = response.Image,
                NumOfProducts = response.NumOfProducts,
                Rate = RateSrvResult.Set(response.Rate),
                Sheba = response.Sheba,
                Phone = response.Phone,
                ServiceCallName = response.ServiceCallName,
                SsoId = response.SsoId
            };
        }
    }
}

using Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models.ResultModels
{
    public class ResultBusiness
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string Image { get; set; }

        public long? NumOfProducts { get; set; }

        public ResultRate Rate { get; set; }

        public string Sheba { get; set; }

        public string Phone { get; set; }

        public string ServiceCallName { get; set; }

        public string SsoId { get; set; }

        public ResultImageInfo ImageInfo { get; set; }

        internal static ResultBusiness Create(ResponseBusiness data)
        {
            if (data == null)
                return null;

            return new ResultBusiness()
            {
                Id = data.Id?.ToSafeString(),
                Name = data.Name,
                Image = data.Image,
                NumOfProducts = data.NumOfProducts,
                Rate = ResultRate.Create(data.Rate),
                Sheba = data.Sheba,
                Phone = data.Phone,
                ServiceCallName = data.ServiceCallName,
                SsoId = data.SsoId,
                ImageInfo = ResultImageInfo.Create(data.ImageInfo)
            };
        }
    }
}

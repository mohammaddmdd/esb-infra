using Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models.ResultModels
{
    public class ResultCallBackUri
    {
        public string Id { get; set; }

        public string CreationDate { get; set; }

        public string Url { get; set; }

        public bool? Active { get; set; }

        public ResultBusiness Business { get; set; }

        public static ResultCallBackUri Create(ResponseCallBackUri data)
        {
            if (data == null)
                return null;

            return new ResultCallBackUri()
            {
                Id = data.Id?.ToSafeString(),
                CreationDate = data.CreationDate,
                Url = data.Url,
                Active = data.Active,
                Business = ResultBusiness.Create(data.Business)
            };
        }
    }
}

using Mediator.Ex.PodIpg.LoanPlanList.Models.ResponseResultModels;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.LoanPlanList.Models.ResultModels
{
    public class GuildSrvResult
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        public ImageInfoSrvResult ImageInfo { get; set; }

        public bool? Selected { get; set; }

        public static GuildSrvResult Set(GuildSrv response)
        {
            if (response == null)
                return null;

            return new GuildSrvResult
            {
                Id = response.Id,
                Name = response.Name,
                Code = response.Code,
                ImageInfo = ImageInfoSrvResult.Set(response.ImageInfo),
                Selected = response.Selected
            };
        }
    }
}
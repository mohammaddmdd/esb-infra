using Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResponseModels;

namespace Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResultModels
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

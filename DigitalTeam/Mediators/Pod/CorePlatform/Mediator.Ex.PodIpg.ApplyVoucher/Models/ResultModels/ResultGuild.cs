using Mediator.Ex.PodIpg.ApplyVoucher.Models.ResponseModels;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Models.ResultModels
{
    public class ResultGuild
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        public ResultImageInfo ImageInfo { get; set; }

        public bool? Selected { get; set; }

        internal static ResultGuild Create(ResponseGuildSrv data)
        {
            if (data == null)
                return null;
            return new ResultGuild()
            {
                Code = data.Code,
                Name = data.Name,
                Id = data.Id,
                ImageInfo = ResultImageInfo.Create(data.ImageInfo),
                Selected = data.Selected,
            };
        }
    }
}

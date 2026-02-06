using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResultModels
{
    public class ResultGuild
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        public ResultGuildImageInfo ImageInfo { get; set; }

        public bool? Selected { get; set; }

        public static ResultGuild Create(ResponseGuild data)
        {
            if (data == null)
                return null;

            return new ResultGuild()
            {
                Code = data.Code,
                Id = data.Id,
                ImageInfo = ResultGuildImageInfo.Create(data.ImageInfo),
                Name = data.Name,
                Selected = data.Selected
            };
        }
    }
}
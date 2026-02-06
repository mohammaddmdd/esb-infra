using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResultModels
{
    public class ResultGuildImageInfo : ResultBaseImageInfo
    {
        public static ResultGuildImageInfo Create(ResponseGuildImageInfo data)
        {
            if (data == null)
                return null;

            return new ResultGuildImageInfo()
            {
                Id = data.Id,
                Name = data.Name,
                ActualHeight = data.ActualHeight,
                ActualWidth = data.ActualWidth,
                Description = data.Description,
                HashCode = data.HashCode,
                Height = data.Height,
                Width = data.Width
            };
        }
    }
}
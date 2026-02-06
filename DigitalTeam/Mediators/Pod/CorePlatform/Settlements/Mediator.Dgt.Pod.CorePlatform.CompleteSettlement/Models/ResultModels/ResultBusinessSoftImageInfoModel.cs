using Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Models.ResultModels
{
    public class ResultBusinessSoftImageInfo : ResultBaseImageInfo
    {
        public static ResultBusinessSoftImageInfo Create(ResponseBusinessSoftImageInfo data)
        {
            if (data == null)
                return null;

            return new ResultBusinessSoftImageInfo()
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
using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResultModels
{
    public class ResultCustomerProfileImageInfo : ResultBaseImageInfo
    {
        public static ResultCustomerProfileImageInfo Create(ResponseCustomerProfileImageInfo data)
        {
            if (data == null)
                return null;

            return new ResultCustomerProfileImageInfo()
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
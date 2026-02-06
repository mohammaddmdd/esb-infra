using Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Models.ResponseModels.BlockCredit;

namespace Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Models.ResultModels.BlockCredit
{
    public class ResultBlockCreditImageInfo
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string HashCode { get; set; }

        public string Description { get; set; }

        public long? ActualWidth { get; set; }

        public long? ActualHeight { get; set; }

        public long? Width { get; set; }

        public long? Height { get; set; }

        public static ResultBlockCreditImageInfo Create(ResponseBlockCreditImageInfo response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultBlockCreditImageInfo
            {
                Id = response.Id,
                Name = response.Name,
                HashCode = response.HashCode,
                Description = response.Description,
                ActualWidth = response.ActualWidth,
                ActualHeight = response.ActualHeight,
                Width = response.Width,
                Height = response.Height,
            };
        }
    }
}

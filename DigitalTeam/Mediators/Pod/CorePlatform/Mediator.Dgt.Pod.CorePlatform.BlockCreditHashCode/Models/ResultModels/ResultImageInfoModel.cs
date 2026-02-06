using Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Models.ResultModels
{
    public class ResultImageInfo
    {

        public long? Id { get; set; }

        public string Name { get; set; }

        public string HashCode { get; set; }

        public string Description { get; set; }

        public long? ActualWidth { get; set; }

        public long? ActualHeight { get; set; }

        public long? Width { get; set; }

        public long? Height { get; set; }


        public static ResultImageInfo Create(ResponseImageInfo data)
        {
            if (data == null)
                return null;

            return new ResultImageInfo()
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

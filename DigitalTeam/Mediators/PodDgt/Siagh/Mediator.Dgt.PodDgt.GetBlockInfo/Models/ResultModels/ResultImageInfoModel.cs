using Mediator.Dgt.PodDgt.GetBlockInfo.Models.ResponseModels;
namespace Mediator.Dgt.PodDgt.GetBlockInfo.Models.ResultModels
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

        internal static ResultImageInfo Create(ResponseImageInfo data)
        {
            if (data == null)
                return null;
            return new ResultImageInfo()
            {
                Id = data.Id,
                Name = data.Name,
                HashCode = data.HashCode,
                Description = data.Description,
                ActualWidth = data.ActualWidth,
                ActualHeight = data.ActualHeight,
                Width = data.Width,
                Height = data.Height
            };
        }
    }
}

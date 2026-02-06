using Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models.ResultModels
{
    public class ResultImageInfo
    {
        public string Id { get; set; }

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
                Id = data.Id?.ToSafeString(),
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

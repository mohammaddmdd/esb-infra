using Mediator.Ex.PodIpg.LoanPlanList.Models.ResponseResultModels;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.LoanPlanList.Models.ResultModels
{
    public class ImageInfoSrvResult
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string HashCode { get; set; }

        public string Description { get; set; }

        public long? ActualWidth { get; set; }

        public long? ActualHeight { get; set; }

        public long? Width { get; set; }

        public long? Height { get; set; }

        public static ImageInfoSrvResult Set(ImageInfoSrv response)
        {
            if (response == null)
                return null;

            return new ImageInfoSrvResult
            {
                Id = response.Id,
                Name = response.Name,
                HashCode = response.HashCode,
                Description = response.Description,
                ActualWidth = response.ActualWidth,
                ActualHeight = response.ActualHeight,
                Width = response.Width,
                Height = response.Height
            };
        }
    }
}

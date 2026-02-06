using Simulator.Shared.Models.ViewModels;

namespace Simulator.Shared.Models.EntityModels
{
    public class ApiKey
    {
        public long Id { get; set; }
        public string Value { get; set; }
        public int AreaId { get; set; }
        public Area Area { get; set; }

        public static ApiKey Set(ApiKeyModels.UpSert insertModel, int areaId)
        {
            return new ApiKey()
            {
                Value = insertModel.Value,
                AreaId = areaId,
            };
        }

        public ApiKeyModels.Index ToIndex()
        {
            return new ApiKeyModels.Index()
            {
                Id = Id,
                Value = Value,
                AreaId = AreaId,
                AreaName = Area != null ? Area.Name : null,
            };
        }
    }
}

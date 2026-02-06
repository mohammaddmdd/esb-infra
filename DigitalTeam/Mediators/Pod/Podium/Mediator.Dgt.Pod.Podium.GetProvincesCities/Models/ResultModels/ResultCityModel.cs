using Mediator.Dgt.Pod.Podium.GetProvincesCities.Models.ResponseModels;

namespace Mediator.Dgt.Pod.Podium.GetProvincesCities.Models.ResultModels
{
    public class ResultCity
    {
        /// <summary>شناسه استان</summary>
        public long? StateId { get; set; }

        /// <summary>نام استان</summary>
        public string StateName { get; set; }

        /// <summary>شناسه شهر</summary>
        public long? Id { get; set; }

        /// <summary>نام شهر</summary>
        public string Name { get; set; }

        public static ResultCity Create(ResponseResult data)
        {
            if (data == null)
                return null;

            return new ResultCity
            {
                StateId = data.StateId,
                StateName = data.StateName,
                Id = data.Id,
                Name = data.Name,
            };
        }
    }
}

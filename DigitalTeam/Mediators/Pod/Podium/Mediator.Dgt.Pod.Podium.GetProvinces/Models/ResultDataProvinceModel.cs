namespace Mediator.Dgt.Pod.Podium.GetProvinces.Models
{
    public class ResultDataProvince
    {
        /// <summary>شناسه استان</summary>
        public long? Id { get; set; }

        /// <summary>نام استان</summary>
        public string Name { get; set; }

        public static ResultDataProvince Create(ResponseResult data)
        {
            if (data == null)
                return null;
            return new ResultDataProvince
            {
                Id = data.Id,
                Name = data.Name
            };
        }
    }
}

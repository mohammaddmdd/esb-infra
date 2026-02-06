using System.Linq;
using System.Collections.Generic;

namespace Mediator.Post.AccuratePosition.Models.SubModels
{
    public class ResultData
    {
        public List<AccuratePositionDataModel> AccuratePositionData { get; set; }

        public static ResultData Set(List<Data> data)
        { 
            if(data is null || !data.Any())
                return null;

            return new ResultData
            {
                AccuratePositionData = data.Select(AccuratePositionDataModel.Set).ToList()
            };
        }
    }
}

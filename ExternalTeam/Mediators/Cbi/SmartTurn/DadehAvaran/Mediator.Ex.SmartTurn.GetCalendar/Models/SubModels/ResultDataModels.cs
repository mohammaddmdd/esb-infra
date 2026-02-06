using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.SmartTurn.GetCalendar.Models.SubModels
{
    public class ResultData
    {
        public long? TotalCount { get; set; }

        public List<DataResult> DataCalendars { get; set; }

        public static ResultData Set(Response model)
        {
            if (model is null) 
                return null;

            return new ResultData
            {
                TotalCount = model.TotalCount,
                DataCalendars = model.Data?.Select(DataResult.Set).ToList()
            };
        }
    }
}

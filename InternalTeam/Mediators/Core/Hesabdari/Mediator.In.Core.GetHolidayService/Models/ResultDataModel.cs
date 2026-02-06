namespace Mediator.In.Core.GetHolidayService.Models
{
    public class ResultDataModel
    {
        public bool IsHoliday { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null || response.HolidayServiceVO == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                IsHoliday = response.HolidayServiceVO.IsHoliday
            };
        }
    }
}

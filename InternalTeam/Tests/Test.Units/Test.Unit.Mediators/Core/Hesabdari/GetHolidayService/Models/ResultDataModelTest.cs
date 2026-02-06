namespace Test.Unit.Mediators.Core.Hesabdari.GetHolidayService.Models
{
    public class ResultDataModelTest
    {
        public bool IsHoliday { get; set; }

        public static ResultDataModelTest Create(ResponseModelTest response)
        {
            if (response == null || response.HolidayServiceVO == null)
            {
                return null;
            }

            return new ResultDataModelTest
            {
                IsHoliday = response.HolidayServiceVO.IsHoliday
            };
        }
    }
}

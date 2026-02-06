using Mediator.Dgt.Pod.SSO.CreateCalendar.Models.ResponseModels;

namespace Mediator.Dgt.Pod.SSO.CreateCalendar.Models.ResultModels
{
    public class ResultCalendar
    {
        public long? CalendarId { get; set; }

        public string CalendarName { get; set; }

        public string Description { get; set; }

        public string TimeZone { get; set; }

        public string AccessLevelCode { get; set; }

        public ResultOwner Owner { get; set; }

        public string Color { get; set; }

        public bool? HideFromList { get; set; }

        public bool? HideFromListPermanently { get; set; }

        public bool? HideEvents { get; set; }

        public string PermissionTypeCode { get; set; }

        public decimal? Lat { get; set; }

        public decimal? Lng { get; set; }

        public bool? Personal { get; set; }

        public bool? Default { get; set; }

        public static ResultCalendar Create(ResponseResult data)
        {
            if (data == null)
                return null;

            return new ResultCalendar()
            {
                AccessLevelCode = data.AccessLevelCode,
                Color = data.Color,
                Default = data.Default,
                Description = data.Description,
                HideEvents = data.HideEvents,
                HideFromList = data.HideFromList,
                HideFromListPermanently = data.HideFromListPermanently,
                CalendarId = data.Id,
                Lat = data.Lat,
                Lng = data.Lng,
                CalendarName = data.Name,
                PermissionTypeCode = data.PermissionTypeCode,
                Personal = data.Personal,
                TimeZone = data.TimeZone,
                Owner = ResultOwner.Create(data.Owner)
            };
        }
    }
}
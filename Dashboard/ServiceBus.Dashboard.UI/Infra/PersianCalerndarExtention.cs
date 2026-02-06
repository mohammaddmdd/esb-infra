using System.Globalization;

namespace ServiceBus.Dashboard.UI.Infra
{
	public static class PersianCalerndarExtention
	{
		static PersianCalendar pc = new PersianCalendar();
		public static string ToShamsiDateTime(this DateTime dt)
		{
			if (dt == null || dt == DateTime.MinValue) return "";
			PersianCalendar pc = new PersianCalendar();
			return $"{pc.GetYear(dt)}/{pc.GetMonth(dt)}/{pc.GetDayOfMonth(dt)} - {pc.GetHour(dt)}:{pc.GetMinute(dt)}:{pc.GetSecond(dt)}";
		}
		public static string ToShamsiDate(this DateTime dt)
		{
			if (dt == null || dt == DateTime.MinValue) return "";

			return $"{pc.GetYear(dt)}/{pc.GetMonth(dt)}/{pc.GetDayOfMonth(dt)}";
		}

		public static DateTime? ConvertPersianDateToDateTime(this string persianDate)
		{
			if (string.IsNullOrWhiteSpace(persianDate))
				return null;

			string[] splitedDate = persianDate.Split('/');
			DateTime? resultDate = new DateTime(int.Parse(splitedDate[0].PersianToEnglishDigits()), int.Parse(splitedDate[1].PersianToEnglishDigits()), int.Parse(splitedDate[2].PersianToEnglishDigits()), new PersianCalendar());
			return resultDate;
		}
	}
}

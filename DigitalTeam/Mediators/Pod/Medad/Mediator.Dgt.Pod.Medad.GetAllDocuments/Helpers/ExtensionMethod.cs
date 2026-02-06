using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Globalization;
using System.Text;

namespace Mediator.Dgt.Pod.Medad.GetAllDocuments.Helpers
{
    public static class ExtensionMethod
    {

        public static string CreateErrorMessage(this List<string> message)
        {
            StringBuilder result = new StringBuilder();

            if (message?.Count() == 1)
                result = result.Append(message.FirstOrDefault().ToSafeString());
            else
            {
                int index = 1;
                message?.ForEach(x => result.Append(string.Concat(index++, "- ", x.ToSafeString(), Environment.NewLine)));
            }

            return result.ToSafeString();
        }


        public static string ToPersianDate(this DateTime date)
        {
            if (date == DateTime.MinValue)
                return null;

            var pc = new PersianCalendar();

            string persianDate =
                pc.GetYear(date).ToString("000#") + "/" +
                pc.GetMonth(date).ToString("0#") + "/" +
                pc.GetDayOfMonth(date).ToString("0#") + " " +
                pc.GetHour(date).ToString("0#") + ":" +
                pc.GetMinute(date).ToString("0#") + ":" +
                pc.GetSecond(date).ToString("0#");

            return persianDate;
        }


    }
}

using System.Globalization;

namespace Mediator.IPG.Report.Helpers
{
    public static class CommonUtility
    {
        private static readonly PersianCalendar _persianAssistante = new PersianCalendar();
        
        public static string ToFaDateTime(this DateTime? dt)
        {
            string result = "";
            if (dt != null && !dt.Equals(DateTime.MinValue))
            {
                result += _persianAssistante.GetYear((DateTime)dt).ToString("000#") + "/";
                result += _persianAssistante.GetMonth((DateTime)dt).ToString("0#") + "/";
                result += _persianAssistante.GetDayOfMonth((DateTime)dt).ToString("0#");
                result += " ";
                result += _persianAssistante.GetHour((DateTime)dt).ToString("0#") + ":";
                result += _persianAssistante.GetMinute((DateTime)dt).ToString("0#") + ":";
                result += _persianAssistante.GetSecond((DateTime)dt).ToString("0#");
            }
            return result;
        }
    }
}

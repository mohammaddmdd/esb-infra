using System.Globalization;

namespace Mediator.Shaparak.GetCardInformation.End.Helpers
{
    public class CommonHelper
    {
        public static DateTime ParseDate(string srtTransactionDate)
        {
            string format = "yyyy/MM/dd HH:mm:ss";
            return DateTime.ParseExact(srtTransactionDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None);
        }                
    }
}

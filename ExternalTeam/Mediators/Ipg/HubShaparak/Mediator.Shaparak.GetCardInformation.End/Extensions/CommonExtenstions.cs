namespace Mediator.Shaparak.GetCardInformation.End.Extensions
{
    public static class CommonExtenstions
    {
        public static long ToTotalMilliseconds(this string srt)
        {
            DateTime.TryParse(srt, out DateTime ipgTransactionDate);
            DateTime sourceDate = new DateTime(1970, 1, 1);
            TimeSpan span = ipgTransactionDate.ToUniversalTime() - sourceDate;
            return (long)span.TotalMilliseconds;
        }
    }
}

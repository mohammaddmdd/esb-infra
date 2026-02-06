namespace Mediator.Shaparak.GetCardInformation.Start.Extensions
{
    public static class CommonExtension
    {
        public static long ToTotalMilliseconds(this DateTime registrationDate)
        {
            DateTime sourceDate = new DateTime(1970, 1, 1);
            TimeSpan span = registrationDate - sourceDate;
            return (long)span.TotalMilliseconds;
        }
        public static int ConvertToInt(this string input)
        {
            var longInput = Convert.ToInt64(input).ToString();
            if (longInput.Length > 8)
                longInput = longInput.Substring(0, 8);
            var intInput = Convert.ToInt32(longInput);
            return intInput;
        }
    }
}

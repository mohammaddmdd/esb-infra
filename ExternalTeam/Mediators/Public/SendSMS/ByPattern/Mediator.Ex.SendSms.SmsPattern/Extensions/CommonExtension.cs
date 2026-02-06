namespace Mediator.Ex.SendSms.SmsPattern.Extensions
{
    public static class CommonExtension
    {
        public static string ToPersianString(this string text)
        {
            var dic = new Dictionary<string, string>() {

                { "ك", "ک" },
                { "دِ", "د" },
                { "بِ", "ب" },
                { "زِ", "ز" },
                { "ذِ", "ذ" },
                { "شِ", "ش" },
                { "سِ", "س" },
                { "ى", "ی" },
                { "ي", "ی" },
                { "١", "۱" },
                { "٢", "۲" },
                { "٣", "۳" },
                { "٤", "۴" },
                { "٥", "۵" },
                { "٦", "۶" },
                { "٧", "۷" },
                { "٨", "۸" },
                { "٩", "۹" },
                { "٠", "۰" }
            };

            foreach (var item in dic)
                text = text.Replace(item.Key, item.Value);

            return text;
        }
    }
}

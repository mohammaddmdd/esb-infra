using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Linq;
using System.Text;

namespace Test.Unit.Shared.Generators
{
    public partial class RandomGenerator
    {
        public static class StringMaker
        {
            public static string Get(int min, int max)
            {
                Random random = new Random();
                var validlength = random.Next(min, max == 0 ? int.MaxValue : max);
                return Get(validlength);
            }

            public static string Get(int size = 0, bool lowerCase = false)
            {
                var builder = new StringBuilder(size);

                char offset = lowerCase ? 'a' : 'A';
                const int lettersOffset = 26;
                size = size == 0 ? _random.Next(5, 30) : size;
                for (var i = 0; i < size; i++)
                {
                    var @char = (char)_random.Next(offset, offset + lettersOffset);
                    builder.Append(@char);
                }

                return lowerCase ? builder.ToString().ToLower() : builder.ToString();
            }

            public static string GetBase64String()
            {
                return Convert.ToBase64String(Guid.NewGuid().ToByteArray());
            }

            public static string GetNumeric(int size)
            {
                var builder = new StringBuilder(size);

                var offset = 0;
                const int lettersOffset = 10;

                for (var i = 0; i < size; i++)
                {
                    var num = _random.Next(offset, offset + lettersOffset);
                    builder.Append(num);
                }

                return builder.ToString();
            }

            public static string GetGuid()
            {
                return Guid.NewGuid().ToString().Replace("-", "");
            }

            public static string GetPerisanDateTime(string format)
            {
                var randomDateTime = DateTimeMaker.GetMiladi();
                return new PersianDateTimeHelper(randomDateTime).ToString(format);
            }

            public static string GetTimeNow()
            {
                var totalTime = DateTime.Now.TimeOfDay.ToString().Split(new[] { "." }, StringSplitOptions.None);
                return totalTime[0];
            }

            public static string GetDateTimeNow(string format = "yyyy/MM/dd HH:mm:ss.zzz")
            {
                return DateTime.Now.ToString(format);
            }
            public static string GetTransactionId3Parts()
            {
                return $"{Get(5)}-{Get(33)}-{Get(4)}";
            }
            public static string GetTransactionId4Parts()
            {
                return $"{Get(5)}-{Get(33)}-{Get(17)}-{Get(4)}";
            }

            public static string GetIban()
            {
                return $"IR{StringMaker.GetNumeric(24)}";
            }
        }
    }
}

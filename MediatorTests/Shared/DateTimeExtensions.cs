using System;
using System.Collections.Generic;
using System.Text;

namespace MediatorTests.Shared
{
    //todo: move to framwork for all sln
    public static class DateTimeExtensions
    {
        public static string ExtractDatePartOfShamsiDate(this string shamsiDate) 
        {
            if (string.IsNullOrEmpty(shamsiDate))
                return string.Empty;

            return shamsiDate.Split('-')[0];
        }

        public static string ExtractTimePartOfShamsiDate(this string shamsiDate) 
        {
            if (string.IsNullOrEmpty(shamsiDate))
                return string.Empty;

            return shamsiDate.Split('-')[1];
        }

    }
}

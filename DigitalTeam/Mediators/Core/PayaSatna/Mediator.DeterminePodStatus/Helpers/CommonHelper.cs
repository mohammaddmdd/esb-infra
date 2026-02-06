using Mediator.DeterminePodStatus.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;

namespace Mediator.DeterminePodStatus.CommonHelpers
{
    public class CommonHelper
    {
        public static bool IsBadRequest(InputRequest model)
        {
            bool flag = false;
            string fromDate = model?.FromDate + model?.FromTime + "000";
            string toDate = model?.ToDate + model?.ToTime + "000";

            if (IsBadDate(model?.FromDate) || IsBadTime(model?.FromTime) ||
                IsBadDate(model?.ToDate) || IsBadTime(model?.ToTime))
                flag = true;
            else if (!fromDate.IsPersianDateValid(out var FromDate) && !flag)
                flag = true;
            else if (!toDate.IsPersianDateValid(out var ToDate) && !flag)
                flag = true;
            else if (!flag && FromDate > ToDate)
                flag = true;
            else if (!flag && ToDate.ToDateTime().Date > DateTime.Now.Date)
                flag = true;
            return flag;
        }

        public static bool IsBadDate(string dateStr)
        {
            var dateSplit = dateStr.Split('/');
            return dateStr?.Length != 10 ||
                    dateSplit.Length != 3 ||
                    string.IsNullOrEmpty(dateSplit[0]) ||
                    string.IsNullOrEmpty(dateSplit[1]) ||
                    string.IsNullOrEmpty(dateSplit[2]);
        }

        public static bool IsBadTime(string timeStr)
        {
            var dateSplit = timeStr.Split(':');
            return timeStr?.Length != 8 ||
                    dateSplit.Length != 3 ||
                    string.IsNullOrEmpty(dateSplit[0]) ||
                    string.IsNullOrEmpty(dateSplit[1]) ||
                    string.IsNullOrEmpty(dateSplit[2]);
        }
    }
}

using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Globalization;

namespace Mediator.In.Core.TransferOrInnerBankCashingForElectronicCheque.Helpers
{
    public class DateHelper
    {
        public static bool IsFutureDate(string persianDate)
        {
            var persianDateParts = persianDate.Split('/');
            var dateTime = new DateTime(persianDateParts[0].ToSafeInt(), persianDateParts[1].ToSafeInt(), persianDateParts[2].ToSafeInt(), new PersianCalendar());
            return dateTime.Date > DateTime.Now.Date;
        }
    }
}
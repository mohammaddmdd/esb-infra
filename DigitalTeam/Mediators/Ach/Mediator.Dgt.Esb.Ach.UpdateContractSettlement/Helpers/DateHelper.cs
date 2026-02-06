using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Mediator.Dgt.Esb.Ach.UpdateContractSettlement.Helpers
{
    public static class DateHelper
    {
        public static DateTime? ToDateTime(this string persianDate, string fieldName, ILogger logger)
        {
            if (string.IsNullOrWhiteSpace(persianDate))
                return null;

            try
            {
                persianDate = persianDate.Replace(" ", "");
                var splitedPersianDate = persianDate.Split('/');

                PersianCalendar pc = new PersianCalendar();
                return new DateTime(splitedPersianDate[0].ToSafeInt(), splitedPersianDate[1].ToSafeInt(), splitedPersianDate[2].ToSafeInt(), pc);

            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                var errorItems = new List<ErrorItem>() { new ErrorItem { Code = 1038, ParamName = fieldName, ParamPath = fieldName } };
                throw new MediatorException("Invalid request.", 1038, errorItems);
            }
        }
    }
}
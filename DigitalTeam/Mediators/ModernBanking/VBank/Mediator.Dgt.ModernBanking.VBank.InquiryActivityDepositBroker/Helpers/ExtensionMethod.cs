using Mediator.Dgt.ModernBanking.VBank.InquiryActivityDepositBroker.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Mediator.Dgt.ModernBanking.VBank.InquiryActivityDepositBroker.Helpers
{
    public static class ExtensionMethod
    {
        public static List<ErrorItem> GenerateErrorListItem(this Dictionary<string, List<string>> errors, ILogger logger)
        {
            List<ErrorItem> errorItems = null;
            try
            {
                if ((errors?.Any()).GetValueOrDefault(false))
                    errorItems = errors?.SelectMany(error => error.Value?.Select(x => new ErrorItem()
                    {
                        Desc = x,
                        Code = (int)RsCodeTypes.WrongInputParameters,
                        ParamName = error.Key,
                        ParamPath = error.Key
                    })).ToList();
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("Error_GenerateErrorListItem", ex);
                errorItems = null;
            }
            return errorItems;
        }

        public static string ConvertPersianToGregorianDate(this string inputDate, string inputDateFormat, string outputFormat, ILogger logger)
        {
            string resultDate;
            try
            {
                DateTime? dateTime = null;
                DateTime? parsedDate = DateTime.TryParseExact(inputDate, inputDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;
                if (parsedDate != null)
                    dateTime = new DateTime(parsedDate.Value.Year,
                                            parsedDate.Value.Month,
                                            parsedDate.Value.Day,
                                            parsedDate.Value.Hour,
                                            parsedDate.Value.Minute,
                                            parsedDate.Value.Second,
                                            parsedDate.Value.Millisecond,
                                            new PersianCalendar());

                resultDate = dateTime?.ToString(outputFormat);
            }
            catch (Exception ex)
            {
                resultDate = null;
                logger.MediatorInFlowCatch("Error_ConvertPersianToGregorianDate", ex);
            }

            return resultDate;
        }
    }
}
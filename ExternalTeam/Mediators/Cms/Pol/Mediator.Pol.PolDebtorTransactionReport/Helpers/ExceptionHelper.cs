using Mediator.Pol.PolDebtorTransactionReport.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Mediator.Pol.PolDebtorTransactionReport.Helpers
{
    public static class ExceptionHelper
    {
        public static ErrorItemWithValue GenerateError(int rsCode, string propertyName, object value = null, string paramPath = null, string message = null)
        {
            return new ErrorItemWithValue
            {
                Code = rsCode,
                Desc = message,
                ParamName = propertyName,
                ParamPath = paramPath == null ? propertyName : paramPath,
                Values = value == null ? null : new List<object> { value }
            };
        }

        public static List<ErrorItemWithValue> GenerateErrors(int rsCode, List<string> propertyNames, object value = null, string paramPath = null, string message = null)
        {
            return propertyNames.Select(s => GenerateError(rsCode, s, value, paramPath, message)).ToList();
        }
    }
}

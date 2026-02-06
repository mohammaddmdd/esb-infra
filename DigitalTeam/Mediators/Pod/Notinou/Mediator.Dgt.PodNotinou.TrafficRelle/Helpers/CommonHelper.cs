using Mediator.Dgt.PodNotinou.TrafficRelle.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.TrafficRelle.Helpers
{
    public static class CommonHelper
    {
        public static void IsNullOrEmpty(string data, string propertyName, ref List<ErrorItemWithValue> errors)
        {
            if (data == null)
                errors.AddRange(ExceptionHelpers.GenerateErrors((int)RsCodeTypes.WrongInputParameters, propertyName, propertyName, null));

            else if (string.IsNullOrWhiteSpace(data))
                errors.AddRange(ExceptionHelpers.GenerateErrors((int)RsCodeTypes.RequiredParameterIsNotEntered, propertyName, propertyName, null));
        }
    }
}

using Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Helpers
{
    public class CommonHelper
    {
        public static void AddOnNotNullOrWhiteSpace(List<KeyValuePair<string, string>> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrWhiteSpace(data))
                dictionary.Add(new KeyValuePair<string, string>(propertyName, data));
        }

        public static void IsNullOrWhiteSpaceTimpeStamp(string data)
        {
            if (data == null)
                throw new MediatorException(ConstVariables.RequiredParameterError, (int)RsCodeTypes.WrongInputParameters, ExceptionHelper.GenerateErrors((int)RsCodeTypes.WrongInputParameters, ConstVariables.PropertyTimestamp, ConstVariables.PropertyTimestamp, null));

            else if (string.IsNullOrWhiteSpace(data))
                throw new MediatorException(ConstVariables.RequiredParameterError, (int)RsCodeTypes.WrongInputParameters, ExceptionHelper.GenerateErrors((int)RsCodeTypes.RequiredParameterIsNotEntered, ConstVariables.PropertyTimestamp, ConstVariables.PropertyTimestamp, null));
        }
    }
}

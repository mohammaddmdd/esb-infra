using Mediator.Ex.Sitaad.SabteAhval.GetEstelam4.Shared;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Sitaad.SabteAhval.GetEstelam4.Helpers
{
    public static class CommonHelper
    {
        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName)
        {
            var isExist = dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue);

            if (isExist && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else
                return dispatcherMessage.ApiOptions[configName];
        }

        public static int MapExceptionTypeToEsb(string exceptionType)
        {
            switch (exceptionType.ToLower())
            {
                case ExceptionTypes.Martyrdom:
                    return (int)RsCodeType.PersonHasAchievedDegreeOfMartyrdom;
                case ExceptionTypes.Suspended:
                    return (int)RsCodeType.WithOriginalIdentityCardInHandReferToRegistryOffice;
                case ExceptionTypes.Marked:
                    return (int)RsCodeType.WithOriginalIdentityCardInHandReferToRegistryOffice;
                case ExceptionTypes.Cancellation:
                    return (int)RsCodeType.InvalidNationalCode;
                case ExceptionTypes.Issue:
                    return (int)RsCodeType.NationalNumberOfApplicantHasChanged;
                default:
                    return 1;

            }
        }
    }
}

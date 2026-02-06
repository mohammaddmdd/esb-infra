using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Helpers
{
    public static class HeaderHelper
    {
        public static void AddSoapHeader(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("SOAPAction"))
                dispatcherMessage.RequestHeaders.Add("SOAPAction", new[] { $"http://tempuri.org/ICarAllPlcys/CIIWSPolicyUniqeCode" });
            else
                dispatcherMessage.RequestHeaders["SOAPAction"] = new[] { $"http://tempuri.org/ICarAllPlcys/CIIWSPolicyUniqeCode" };
        }
    }
}
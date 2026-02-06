using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Mana.AllowedToEnrollCard.Helpers
{
    public class StaticValuesHelper
    {
        public static void AddToStaticValues(DispatcherMessage dispatcherMessage,Dictionary<string, string> values)
        {
            if (dispatcherMessage.StaticValues == null)
                dispatcherMessage.StaticValues = new Dictionary<string, string>();

            foreach (var value in values)
            {
                if (!dispatcherMessage.StaticValues.ContainsKey(value.Key))
                    dispatcherMessage.StaticValues.Add(value.Key, value.Value);
                else
                    dispatcherMessage.StaticValues[value.Key] = value.Value;
            }
        }
    }
}

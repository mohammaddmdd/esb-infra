using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Text;

namespace Mediator.Dgt.Pod.Podium.GetLastConscriptStatus.Helpers
{
    internal static class ExtentionMethod
    {
        public static string CreateErrorMessage(this List<string> message)
        {
            StringBuilder result = new StringBuilder();
            if ((message?.Any()).GetValueOrDefault(false))
                result = result.Append("");
            else if (message?.Count() == 1)
                result = result.Append(message.FirstOrDefault().ToSafeString());
            else


            {
                int index = 1; message?.ForEach(x => result.Append(string.Concat(index++, "- ", x.ToSafeString(), Environment.NewLine)));
            }
            return result.ToSafeString();
        }
    }
}

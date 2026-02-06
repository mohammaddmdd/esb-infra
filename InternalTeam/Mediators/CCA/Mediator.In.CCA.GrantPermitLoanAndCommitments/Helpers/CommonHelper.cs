using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.CCA.GrantPermitLoanAndCommitments.Helpers
{
    public class CommonHelper
    {

        public static void ValidateToken(IDispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.Where(x => x.Key.Contains("AccessToken", System.StringComparison.OrdinalIgnoreCase)).AnyNotNull())
            {
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, ParamName = "AccessToken", ParamPath = "Header" } });
            }
            else
                dispatcherMessage.RequestHeaders["Access-Token"] = new[] { dispatcherMessage.RequestHeaders.Where(x => x.Key.Contains("AccessToken", System.StringComparison.OrdinalIgnoreCase)).FirstOrDefault().Value.FirstOrDefault() };
        }

        public static void ValidateCustomerNumbers(DispatcherMessage dispatcherMessage, List<string> customerNumbers)
        {
            var errorList = new List<ErrorItem>();
            if(!customerNumbers.Any())
            {
                errorList.Add(new ErrorItem { Code = 3064, ParamName = $"CustomerNumbers", ParamPath = $"CustomerNumbers" });
            }
            if (customerNumbers?.Count > 0)
            {
                for (int i = 0; i < customerNumbers.Count; i++)
                {
                    if (string.IsNullOrEmpty(customerNumbers[i]) || customerNumbers[i].Any(ch => !char.IsDigit(ch)))
                    {
                        errorList.Add(new ErrorItem { Code = 3064, ParamName = $"CustomerNumbers", ParamPath = $"CustomerNumbers[{i}]" });
                    }
                }
            }
            if (errorList.Any())
                throw new MediatorException("Invalid input", 1038, errorList);
        }
    }
}

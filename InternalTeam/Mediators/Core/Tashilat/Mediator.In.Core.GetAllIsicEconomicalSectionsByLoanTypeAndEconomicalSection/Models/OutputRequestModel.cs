using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.GetAllIsicEconomicalSectionsByLoanTypeAndEconomicalSection.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest)
        {

            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""get-all-isic-economical-sections-by-loanType-and-economical-section"">
                                    <parameter key=""loanTypeCode"" value=""{inputRequest.LoanTypeCode}"" type=""constant""/>
                                    <parameter key=""economicalSectionCode"" value=""{inputRequest.EconomicalSectionCode}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}

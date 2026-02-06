using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.UnsettleLoan.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            string location = null;
            if (!string.IsNullOrWhiteSpace(inputRequestModel.Location))
            {
                location = $@"<parameter key=""location"" value=""{inputRequestModel.Location}"" type=""constant""/>";
            }

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""unsettle-loan"">
                                    <parameter key=""fileNumber"" value=""{inputRequestModel.FileNumber}"" type=""constant""/>
                                    <parameter key=""transactionCode"" value=""{inputRequestModel.TransactionCode}"" type=""constant""/>
                                    <parameter key=""interestGlEntity"" value=""{inputRequestModel.InterestGlEntity}""/>
                                    {location}
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}

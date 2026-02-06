using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.GetIlcCreditInquiry.Models
{
    public class OutputRequest
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <list version=""2"">
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                            <usecase name=""get-ilc-credit-inquiry-for-service"">
                                <parameter key=""centralBankCode"" value=""{inputRequestModel.CentralBankCode}""/>
                                <parameter key=""beneficiaryNationalCode"" value=""{inputRequestModel.BeneficiaryNationalCode}""/>
                            </usecase>
                        </usecases>
                    </list>";

        }
    }
}

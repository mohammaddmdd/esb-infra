using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.GroupPaymentValidateFileChecksum.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel requestModel, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                        <list version=""2"">
                                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                                <usecase name=""group-payment-validate-file-checksum"">
                                                       <parameter key=""fileName"" value=""{requestModel.FileName}"" type=""constant""/>
                                                       <parameter key=""checksum"" value=""{requestModel.Checksum}"" type=""constant""/>
                                                </usecase>
                                            </usecases>
                                        </list>";
        }
    }
}

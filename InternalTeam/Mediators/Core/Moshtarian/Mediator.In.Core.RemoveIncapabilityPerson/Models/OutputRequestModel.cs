using Renci.SshNet.Security;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.RemoveIncapabilityPerson.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequestModel inputRequest, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];


            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <list>
                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative""
                              basedir=""/resources/initialization"">
                        <usecase pattern=""pattern/customer/remove-incapable-person-to-list-for-service.txt"" subsystem=""customer""
                                 name=""remove-incapable-person-to-list-for-service"">
                            <request no=""1"">
                            <parameter type=""constant"" value=""{inputRequest.CustomerNumber}""  key=""customerNumber""/>
                            <parameter type=""constant"" value=""{inputRequest.RemoveIncapableDate}""  key=""removeIncapableDate""/>
                            <parameter type=""constant"" value=""{inputRequest.NationalCode}""  key=""nationalCode""/>
                            <parameter type=""constant"" value=""{inputRequest.RemoveMailNumber}""  key=""removeMailNumber""/>
                            <parameter type=""constant"" value=""{inputRequest.RemoveMailDate}""  key=""removeMailDate""/>
                            <parameter type=""constant"" value=""{inputRequest.RemoverReferenceReporter}""  key=""removerReferenceReporter""/>
                            </request>
                        </usecase>
                    </usecases>
                    </list>";
        }
    }
}
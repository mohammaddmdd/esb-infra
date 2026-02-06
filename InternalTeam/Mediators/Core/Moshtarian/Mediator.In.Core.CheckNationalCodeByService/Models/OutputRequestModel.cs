using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.CheckNationalCodeByService.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel inputRequestModel,DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list>
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns/v1"">
                                <usecase pattern=""check-national-code-by-service.txt"" subsystem=""customer"" name=""check-national-code-by-service"" >
                                    <request no=""1"">
                                        <parameter key=""nationalCode"" type=""constant"" value=""{inputRequestModel.NationalCode}""/>
                                        <parameter key=""isForeign"" type=""constant"" value=""{inputRequestModel.IsForeign}""/>
                                        <parameter key=""isReal"" type=""constant"" value=""{inputRequestModel.IsReal}""/>
                                    </request>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}

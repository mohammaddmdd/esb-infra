using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.ChangeLiveStatusRealCustomer.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage )
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <list>
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns/v1"">
                            <usecase pattern=""change-live-status-real-customer.txt"" subsystem=""customer"" name=""change-live-status-real-customer"">
                                <request no=""1"">
                                    <parameter key=""customerNumber"" value=""{inputRequestModel.CustomerNumber}"" type=""constant""/>
                                    <parameter key=""changeStatus"" value=""{inputRequestModel.ChangeStatus}"" type=""constant""/>
                                    <parameter key=""description"" value=""{inputRequestModel.Description}"" type=""constant""/>
                                    <parameter key=""deathDate"" value=""{inputRequestModel.DeathDate}"" type=""constant""/>
                                </request>
                            </usecase>
                        </usecases>
                    </list>";
        }
    }
}

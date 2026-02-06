using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.ChangeCustomerNumber.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list>
                            <usecases username=""{username}"" password=""{password}"" currentBranch=""{currentBranch}"" ip=""{ip}"" addressmode=""relative""
                                      basedir=""/resources/initialization"">
                                <usecase pattern=""pattern/customer/change-customerNumber.txt"" subsystem=""customer"" name=""change-customerNumber"">
                                    <request no=""1""/>
                                    <request no=""2"">
                                        <parameter key=""oldCNO"" value=""{inputRequestModel.OldCustomerNumber}"" type=""constant""/>
                                        <parameter key=""newCNO"" value=""{inputRequestModel.NewCustomerNumber}"" type=""constant""/>
                                    </request>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}

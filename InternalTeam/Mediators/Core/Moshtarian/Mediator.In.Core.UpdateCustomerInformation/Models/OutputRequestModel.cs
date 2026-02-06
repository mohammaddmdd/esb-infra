using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.UpdateCustomerInformation.Models
{
    public class OutputRequestModel
    {
        public static string GenerateXmlRequest(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                        <list>
                                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns/v1"">
                                                <usecase pattern=""real-customer-update-custom-service.txt"" subsystem=""customer"" name=""real-customer-update-custom-service"">
                                                    <request no=""1"">
                                                        <parameter key=""customerNumber"" value=""{inputRequestModel.CustomerNumber}"" type=""constant""/>
                                                        <parameter key=""cellPhoneNumber"" value=""{inputRequestModel.CellPhoneNumber}"" type=""constant""/>
                                                        <parameter key=""education"" value=""{inputRequestModel.Education}"" type=""constant""/>
                                                        <parameter key=""birthLocation"" value=""{inputRequestModel.BirthLocation}"" type=""constant""/>
                                                        <parameter key=""registerLocation"" value=""{inputRequestModel.RegisterLocation}"" type=""constant""/>
                                                        <parameter key=""nationalCodeSerialNumber"" value=""{inputRequestModel.NationalCodeSerialNumber}"" type=""constant""/>
                                                        <parameter key=""createJob"" value=""{inputRequestModel.CreateJob.ToSafeJson().Replace('"','\'')}"" type=""constant""/>
                                                    </request>
                                                </usecase>
                                            </usecases>
                                        </list>";
        }

        
    }
}

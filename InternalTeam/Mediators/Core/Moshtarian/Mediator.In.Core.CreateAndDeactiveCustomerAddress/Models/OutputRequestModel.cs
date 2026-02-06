using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.CreateAndDeactiveCustomerAddress.Models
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
                            <list>
                                <usecases  username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns/v1"">
                                    <usecase pattern=""create-and-de-active-address-customer-service.txt"" subsystem=""customer"" name=""create-and-de-active-address-customer-service"">
                                        <request no=""1"">
                                            <parameter key=""customerNumber"" value=""{inputRequestModel.CustomerNumber}"" type=""constant""/>
                                            <parameter key=""postalCode"" value=""{inputRequestModel.PostalCode}"" type=""constant""/>
                                            <parameter key=""phoneNo"" value=""{inputRequestModel.PhoneNumber}"" type=""constant""/>
                                            <parameter key=""addressType"" value=""{inputRequestModel.AddressType}"" type=""constant""/>
                                            <parameter key=""provinceCode"" value=""{inputRequestModel.ProvinceCode}"" type=""constant""/>
                                            <parameter key=""cityCode"" value=""{inputRequestModel.CityCode}"" type=""constant""/>
                                            <parameter key=""street"" value=""{inputRequestModel.Street}"" type=""constant""/>
                                            <parameter key=""alley"" value=""{inputRequestModel.Alley}"" type=""constant""/>
                                            <parameter key=""plaque"" value=""{inputRequestModel.Plaque}"" type=""constant""/>
                                            <parameter key=""floor"" value=""{inputRequestModel.Floor}"" type=""constant""/>
                                            <parameter key=""unit"" value=""{inputRequestModel.Unit}"" type=""constant""/>
                                        </request>
                                    </usecase>
                                </usecases>
                            </list>";
        }
    }
}

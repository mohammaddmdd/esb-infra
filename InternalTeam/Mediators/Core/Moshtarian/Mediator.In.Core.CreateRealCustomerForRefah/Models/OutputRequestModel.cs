using ServiceBus.ApiGateway.Core.Business.MessageQueue;


namespace Mediator.In.Core.CreateRealCustomerForRefah.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list>
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative""
                                      basedir=""/resources/initialization"">
                                <usecase pattern=""pattern/customer/create-real-customer-for-refah.txt"" subsystem=""customer""
                                         name=""create-real-customer-for-refah"">
                                    <request no=""1"">
                                        <parameter key=""customerNumber"" value=""{inputRequest.CustomerNumber}"" type=""constant""/>
                                        <parameter key=""nationalCode"" value=""{inputRequest.NationalCode}"" type=""constant""/>
                                        <parameter key=""jobType"" value=""{inputRequest.JobType}"" type=""constant""/>
                                        <parameter key=""contactNumber"" value=""{inputRequest.ContactNumber}"" type=""constant""/>
                                        <parameter key=""nationality"" value=""{inputRequest.Nationality}"" type=""constant""/>
                                        <parameter key=""identificationInfoType"" value=""{inputRequest.IdentificationInfoType}"" type=""constant""/>
                                        <parameter key=""identificationInfoNumber"" value=""{inputRequest.IdentificationInfoNumber}"" type=""constant""/>
                                        <parameter key=""issueDate"" value=""{inputRequest.IssueDate}"" type=""constant""/>
                                        <parameter key=""toDate"" value=""{inputRequest.ToDate}"" type=""constant""/>
                                    </request>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}
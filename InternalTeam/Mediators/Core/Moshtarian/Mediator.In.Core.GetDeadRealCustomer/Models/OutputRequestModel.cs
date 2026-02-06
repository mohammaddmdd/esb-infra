namespace Mediator.In.Core.GetDeadRealCustomer.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest, string username, string password, string ip)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list>
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns/v1"">
                                <usecase pattern=""get-dead-real-customer-info-created-by-pod-service.txt"" subsystem=""customer"" name=""get-dead-real-customer-info-created-by-pod-service"">
                                    <request no=""1"">
                                        <parameter key=""customerNumber"" value=""{inputRequest.CustomerNumber}"" type=""constant""/>
                                        <parameter key=""nationalCode"" value=""{inputRequest.NationalCode}"" type=""constant""/>
                                    </request>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}

using Mediator.Core.GetCustomerAccountLightList.Helpers;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Core.GetCustomerAccountLightList.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];



            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""get-customer-account-light-list"">
                                    <parameter key=""customerId"" value=""{inputRequest.CustomerId}"" type=""constant""/>
                                    <parameter key=""nationalId"" value=""{inputRequest.NationalId}"" type=""constant""/>
                                    <parameter key=""relationTypeList"" value=""{inputRequest.RelationTypeList.GetRelationTypeList()}"" type=""constant""/>
                                    <parameter key=""simplifyMode"" value=""{inputRequest.SimplifyMode}"" type=""constant""/>
                                    {AddFirstIndex(inputRequest)}
                                    {AddRsultCount(inputRequest)}
                                </usecase>
                            </usecases>
                        </list>";
        }

        private static string AddFirstIndex(InputRequestModel inputRequest)
        {
            if (inputRequest.FirstIndex.HasValue)
            {
                return $@"<parameter key=""firstIndex"" value=""{inputRequest.FirstIndex}"" type=""constant""/>";
            }
            else
                return string.Empty;
        }
        private static string AddRsultCount(InputRequestModel inputRequest)
        {
            if (inputRequest.MaxCount.HasValue)
            {
                return $@"<parameter key=""resultCount"" value=""{inputRequest.MaxCount}"" type=""constant""/>";
            }
            else
                return string.Empty;
        }
    }
}
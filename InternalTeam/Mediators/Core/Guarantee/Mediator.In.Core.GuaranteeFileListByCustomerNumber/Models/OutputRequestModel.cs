using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.GuaranteeFileListByCustomerNumber.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest)
        {
            string username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            string password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            string ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            string currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];


            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                        <usecases currentBranch=""{currentBranch}"" ip=""{ip}"" password=""{password}"" username=""{username}"">
                        <usecase name=""guarantee-file-list-by-customer-number-service"">
                        <parameter value=""{inputRequest.CustomerNumber}"" key=""customerNumber""/>
                        <parameter value=""{inputRequest.StakeholderNationalCode}"" key=""stakeholderNationalCode""/>
                        <parameter value=""{inputRequest.Status}"" key=""status""/>
                        <parameter value=""{inputRequest.IssueDateFrom}"" key=""issueDateFrom""/>
                        <parameter value=""{inputRequest.IssueDateTo}"" key=""issueDateTo""/>
                        <parameter value=""{inputRequest.ExpireDateFrom}"" key=""expireDateFrom""/>
                        <parameter value=""{inputRequest.ExpireDateTo}"" key=""expireDateTo""/>
                        <parameter value=""{inputRequest.PageNumber}"" key=""pageNumber""/>
                        <parameter value=""{inputRequest.PageSize}"" key=""recordsNumberInPage""/>
                        </usecase>
                        </usecases>
                        </list>";

        }
    }
}

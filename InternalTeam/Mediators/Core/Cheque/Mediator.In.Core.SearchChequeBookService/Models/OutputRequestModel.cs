using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.SearchChequeBookService.Models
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
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                            <usecase name=""search-chequeBook-service"" subsystem=""cheque"" pattern=""search-chequeBook-service.txt"">
                                <request no=""1"">
                                    <parameter type=""constant"" key=""firstResult"" value=""{inputRequestModel.FirstResult}""/>
                                    <parameter type=""constant"" key=""maxResult"" value=""{inputRequestModel.MaxResult}""/>
                                    <parameter type=""constant"" key=""fromIssueDate"" value=""{inputRequestModel.FromIssueDate}""/>
                                    <parameter type=""constant"" key=""toIssueDate"" value=""{inputRequestModel.ToIssueDate}""/>
                                    <parameter type=""constant"" key=""committedDepositNumber"" value=""{inputRequestModel.CommittedDepositNumber}""/>
                                    <parameter type=""constant"" key=""customerNumber"" value=""{inputRequestModel.CustomerNumber}""/>
                                    <parameter type=""constant"" key=""issuerBranchCode"" value=""{inputRequestModel.IssuerBranchCode}""/>
                                    <parameter type=""constant"" key=""chequeBookType"" value=""{inputRequestModel.ChequeBookType}""/>
                                    <parameter type=""constant"" key=""state"" value=""{inputRequestModel.State}""/>
                                    <parameter type=""constant"" key=""numOfCheques"" value=""{inputRequestModel.NumOfCheques}""/>
                                </request>
                            </usecase>
                        </usecases>
                    </list>";
        }
    }
}
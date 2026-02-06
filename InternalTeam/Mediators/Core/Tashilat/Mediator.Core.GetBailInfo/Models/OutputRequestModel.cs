using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Core.GetBailInfo.Models
{
    internal class OutPutRequestModel
    {
        public static string GenerateXmlRequest(DispatcherMessage dispatcherMessage, InputRequestModel requestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
                    <list>
                      <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{currentBranch}"">
                        <usecase usePattern=""true"" pattern=""/authenticity-of-guarantee.txt"" subsystem=""guarantee"" name=""authenticity-of-guarantee"">
                          <request no=""1"">        
                            <parameter type=""constant"" key=""centralBankCode"" value=""{requestModel.CentralBankCode}"" />
                            <parameter type=""constant"" key=""stakeholderNationalCode"" value=""{requestModel.NationalCode}"" />
	                        <parameter type=""constant"" key=""guaranteeFileCode"" value=""{requestModel.GuaranteeNo}"" />
                            <parameter type=""constant"" key=""isDefaultCurrency"" value=""{requestModel.IsDefaultCurrency.ToString().ToLower()}"" />
                            <parameter type=""constant"" key=""branchCode"" value=""{requestModel.BranchCode}"" />
                            <parameter type=""constant"" key=""cost"" value=""{requestModel.Amount}"" />
                            <parameter type=""constant"" key=""issueDate"" value=""{requestModel.IssueDate}"" />
                            <parameter type=""constant"" key=""expireDate"" value=""{requestModel.ExpireDate}"" />
                            <parameter type=""constant"" key=""mustIssued"" value=""{requestModel.MustIssued?.ToString().ToLower()}"" />
                          </request>
                        </usecase>
                      </usecases>
                    </list>";
        }
    }
}
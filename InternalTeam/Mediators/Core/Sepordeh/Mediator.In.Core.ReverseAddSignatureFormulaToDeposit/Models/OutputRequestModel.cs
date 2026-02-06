using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;

namespace Mediator.In.Core.ReverseAddSignatureFormulaToDeposit.Models
{
    public class OutputRequestModel
    {
        public static async Task<string> Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest, IRequestManager requestManager)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""reverse-add-signature-formula-to-deposit"" >
                                    <parameter key=""transactionId"" value=""{inputRequest.TransactionId}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}

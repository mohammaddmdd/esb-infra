using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Linq;

namespace Mediator.In.Core.AddSignatureFormulaToDeposit.Models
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
                                <usecase name=""add-signature-formula-to-deposit"" transactionId=""{inputRequest.TransactionId}"">
                                    <parameter key=""depositNumber"" value=""{inputRequest.DepositNumber}"" type=""constant""/>
                                    <parameter key=""identificationDocs"" value=""{CreateIndetificationDocs(inputRequest)}"" type=""constant""/>
                                    <parameter key=""formulaSignatureCondition"" value=""{inputRequest.FormulaSignatureCondition}"" type=""constant""/>
                                    <parameter key=""date"" value=""{inputRequest.Date}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }

        private static string CreateIndetificationDocs(InputRequestModel inputRequest)
        {
            if (inputRequest.IdentificationDocs == null || !inputRequest.IdentificationDocs.Any())
            {
                return string.Empty;
            }
            else
            {
                return string.Join('#', inputRequest.IdentificationDocs);
            }
        }
    }
}

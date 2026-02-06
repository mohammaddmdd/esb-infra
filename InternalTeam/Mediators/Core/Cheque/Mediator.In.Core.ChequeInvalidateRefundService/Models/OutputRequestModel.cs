using Mediator.In.Core.ChequeInvalidateRefundService.Helpers;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.ChequeInvalidateRefundService.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            CommonHelpers.HoldersJoins(inputRequestModel.Holders, out string shahabId, out string idCode, out string identifierTypeCode);

            CommonHelpers.RefundersJoins(inputRequestModel.Refunders, out string refunderShahabId,
                out string refundetIdCode, out string refunderIdentifierTypeCode);

            CommonHelpers.RefunderAgentsJoins(inputRequestModel.RefunderAgents, out string agentOrLawyerShahabId,
                out string agentOrLawyerIdCode, out string agentOrLawyerIdentifierTypeCode);

            var dueDate = inputRequestModel.DueDate.Replace("/", "");

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                <list version=""2"">
                                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                        <usecase name=""cheque-invalidate-and-pichak-refund-service"">
                                            <parameter key=""sayadId"" value=""{inputRequestModel.SayadId}"" type=""constant""/>
                                            <parameter key=""serialNo"" value=""{inputRequestModel.SerialNo}"" type=""constant""/>
                                            <parameter key=""seriesNo"" value=""{inputRequestModel.SeriesNo}"" type=""constant""/>
                                            <parameter key=""fromIBAN"" value=""{inputRequestModel.FromIban}"" type=""constant""/>
                                            <parameter key=""amount"" value=""{inputRequestModel.Amount}"" type=""constant""/>
                                            <parameter key=""dueDate"" value=""{dueDate}"" type=""constant""/>
                                            <parameter key=""toIBAN"" value=""{inputRequestModel.ToIban}"" type=""constant""/>
                                            <parameter key=""bankCode"" value=""{inputRequestModel.BankCode}"" type=""constant""/>
                                            <parameter key=""branchCode"" value=""{inputRequestModel.BranchCode}"" type=""constant""/>
                                            <parameter key=""chequeType"" value=""{inputRequestModel.ChequeType}"" type=""constant""/>
                                            <parameter key=""shahabId"" value=""{shahabId}"" type=""constant""/>
                                            <parameter key=""idCode"" value=""{idCode}"" type=""constant""/>
                                            <parameter key=""identifierTypeCode"" value=""{identifierTypeCode}"" type=""constant""/>
                                            <parameter key=""refunderShahabId"" value=""{refunderShahabId}"" type=""constant""/>
                                            <parameter key=""refundetIdCode"" value=""{refundetIdCode}"" type=""constant""/>
                                            <parameter key=""refunderIdentifierTypeCode"" value=""{refunderIdentifierTypeCode}"" type=""constant""/>
                                            <parameter key=""agentOrLawyerShahabId"" value=""{agentOrLawyerShahabId}"" type=""constant""/>
                                            <parameter key=""agentOrLawyerIdCode"" value=""{agentOrLawyerIdCode}"" type=""constant""/>
                                            <parameter key=""agentOrLawyerIdentifierTypeCode"" value=""{agentOrLawyerIdentifierTypeCode}"" type=""constant""/>
                                        </usecase>
                                    </usecases>
                                </list>";
        }


    }
}

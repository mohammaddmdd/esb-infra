using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Satna.SearchSatnaDetailsFromCore.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel requestModel)
        {
 
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                        <usecase name=""search-c2c-messages"" transactionId="""">
                            <parameter key=""firstResult"" value=""{requestModel.FirstResult}"" type=""constant""/>
                            <parameter key=""maxResult"" value=""{requestModel.MaxResult}"" type=""constant""/>
                            <parameter key=""senderDepositNumberOrIban"" value=""{requestModel.SourceDepositNumberOrIban}"" type=""constant""/>
                            <parameter key=""destIban"" value=""{requestModel.DestinationIban}"" type=""constant""/>
                            <parameter key=""referenceNumber"" value=""{requestModel.ReferenceNumber}"" type=""constant""/>
                            <parameter key=""userReferenceNumber"" value=""{requestModel.UserReferenceNumber}"" type=""constant""/>
                            <parameter key=""typeId"" value=""{requestModel.TypeId}"" type=""constant""/>
                            <parameter key=""requestFromDate"" value=""{requestModel.RequestFromDate}"" type=""constant""/>
                            <parameter key=""requestToDate"" value=""{requestModel.RequestToDate}"" type=""constant""/>
                            <parameter key=""costFrom"" value=""{requestModel.FromAmount}"" type=""constant""/>
                            <parameter key=""costTo"" value=""{requestModel.ToAmount}"" type=""constant""/>
                            <parameter key=""transactionNumber"" value=""{requestModel.TransactionNumber}"" type=""constant""/>
                            <parameter key=""transactionId"" value=""{requestModel.TransactionId}"" type=""constant""/>
                            <parameter key=""customerNumber"" value=""{requestModel.CustomerNumber}"" type=""constant""/>
                            <parameter key=""branchCode"" value=""{requestModel.BranchCode}"" type=""constant""/>
                            <parameter key=""statusId"" value=""{requestModel.Status}"" type=""constant""/>
                            <parameter key=""receiverFirstName"" value=""{requestModel.ReceiverFirstName}"" type=""constant""/>
                            <parameter key=""receiverLastName"" value=""{requestModel.ReceiverLastName}"" type=""constant""/>
                            <parameter key=""requestFromTime"" value=""{requestModel.RequestFromTime}"" type=""constant""/>
                            <parameter key=""requestToTime"" value=""{requestModel.RequestToTime}"" type=""constant""/>
                        </usecase>
                        </usecases>
                        </list>";
        }
    }
}

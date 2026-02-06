using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.SearchDDCO.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""search-ddco"">
                                    <parameter key=""mandateRequestId"" value=""{inputRequestModel.MandateRequestId}"" type=""constant""/>
                                    <parameter key=""fileUniqueIdentifier"" value=""{inputRequestModel.FileUniqueIdentifier}"" type=""constant""/>
                                    <parameter key=""fromRegDate"" value=""{inputRequestModel.FromRegDate}"" type=""constant""/>
                                    <parameter key=""toRegDate"" value=""{inputRequestModel.ToRegDate}"" type=""constant""/>
                                    <parameter key=""fromDueDate"" value=""{inputRequestModel.FromDueDate}"" type=""constant""/>
                                    <parameter key=""toDueDate"" value=""{inputRequestModel.ToDueDate}"" type=""constant""/>
                                    <parameter key=""preNotificationId"" value=""{inputRequestModel.PreNotificationId}"" type=""constant""/>
                                    <parameter key=""endToEndId"" value=""{inputRequestModel.EndToEndId}"" type=""constant""/>
                                    <parameter key=""creditorIban"" value=""{inputRequestModel.CreditorIban}"" type=""constant""/>
                                    <parameter key=""debtorIban"" value=""{inputRequestModel.DebtorIban}"" type=""constant""/>
                                    <parameter key=""amountFrom"" value=""{inputRequestModel.AmountFrom}"" type=""constant""/>
                                    <parameter key=""amountTo"" value=""{inputRequestModel.AmountTo}"" type=""constant""/>
                                    <parameter key=""debtorBank"" value=""{inputRequestModel.DebtorBank}"" type=""constant""/>
                                    <parameter key=""state"" value=""{inputRequestModel.State}"" type=""constant""/>
                                    <parameter key=""customerNumber"" value=""{inputRequestModel.CustomerNumber}"" type=""constant""/>
                                    <parameter key=""firstIndex"" value=""{inputRequestModel.FirstIndex}"" type=""constant""/>
                                    <parameter key=""maxResult"" value=""{inputRequestModel.MaxResult}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}
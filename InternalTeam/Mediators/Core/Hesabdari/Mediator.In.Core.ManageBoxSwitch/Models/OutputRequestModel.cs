using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.ManageBoxSwitch.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            string currentDate = null;
            if (!string.IsNullOrEmpty(inputRequestModel.CurrentDate))
            {
                currentDate = $@"currentDate=""{inputRequestModel.CurrentDate}""";
            }

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list>
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns/v1"">
                                <usecase  pattern=""manage-box-switch-service.txt"" subsystem=""gl"" name=""manage-box-switch-service"" {currentDate}>
                                    <request no=""1""/>
                                    <request no=""2"">
                                        <parameter key=""branchId"" value=""select br.id from Branch as br where br.code = '{inputRequestModel.BranchId}'"" type=""query""/>
                                        <parameter key=""userName"" value=""{inputRequestModel.UserName}"" type=""constant""/>
                                        <parameter key=""currencyId"" value=""select cr.id from Currency as cr where cr.swiftInfo.swiftCode = '{inputRequestModel.CurrencyId}'"" type=""query""/>
                                    </request>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}
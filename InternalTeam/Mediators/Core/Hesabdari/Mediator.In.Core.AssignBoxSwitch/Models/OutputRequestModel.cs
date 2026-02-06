using Mediator.In.Core.AssignBoxSwitch.Common;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.AssignBoxSwitch.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {
            string username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            string password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            string ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            string currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list>
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{currentBranch}"">
                        <usecase pattern=""assign-box-switch.txt"" subsystem=""gl"" name=""ASSIGN_BOX_SWITCH"">
                        <request no=""1"">
                        <parameter key=""uid"" value=""{inputRequestModel.UserId}"" type=""constant""/>
                        <parameter key=""password"" value=""{inputRequestModel.Password}"" type=""constant""/>
                        <parameter key=""expirationDate"" value=""{inputRequestModel.ExpirationDate}"" type=""constant""/>
                        <parameter key=""branchId"" value=""select br.id from Branch br where br.code = '{inputRequestModel.BranchId}'"" type=""query""/>
                        <parameter key=""userGroupExpDate"" value=""{inputRequestModel.UserGroupExpDate}"" type=""constant""/>
                        <parameter key=""currencyId"" value=""select cr.id from Currency cr where cr.swiftInfo.swiftCode = '{inputRequestModel.CurrencyId}'"" type=""query""/>
                        <parameter key=""currencies"" value=""select cr.id from Currency cr where cr.swiftInfo.swiftCode in('{inputRequestModel.Currencies.GetCurrencies()}')"" type=""query""/>
                        <parameter key=""insuranceAmount"" value=""{inputRequestModel.InsuranceAmount}"" type=""constant""/><parameter key=""withdrawCeilAmount"" value=""{inputRequestModel.WithdrawCeilAmount}"" type=""constant""/>
                        </request>
                        </usecase>
                        </usecases>
                        </list>";
        }
    }
}

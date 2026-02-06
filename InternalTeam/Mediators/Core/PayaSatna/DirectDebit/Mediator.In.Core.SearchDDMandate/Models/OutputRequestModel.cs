using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.SearchDDMandate.Models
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
    <usecases username=""{username}""  password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""search-dd-mandate"">
            <parameter key=""mandateRequestId"" value=""{inputRequestModel.MandateRequestId}"" type=""constant""/>
            <parameter key=""customerNumber"" value=""{inputRequestModel.CustomerNumber}"" type=""constant""/>
            <parameter key=""issueBranchCode"" value=""{inputRequestModel.IssueBranchCode}"" type=""constant""/>
            <parameter key=""referredDocNo"" value=""{inputRequestModel.ReferredDocNo}"" type=""constant""/>
            <parameter key=""debtorNationalCode"" value=""{inputRequestModel.DebtorNationalCode}"" type=""constant""/>
            <parameter key=""debtorIban"" value=""{inputRequestModel.DebtorIban}"" type=""constant""/>
            <parameter key=""creditorNationalCode"" value=""{inputRequestModel.CreditorNationalCode}"" type=""constant""/>
            <parameter key=""creditorIban"" value=""{inputRequestModel.CreditorIban}"" type=""constant""/>
            <parameter key=""bank"" value=""{inputRequestModel.Bank}"" type=""constant""/>
            <parameter key=""fromRegisterDate"" value=""{inputRequestModel.FromRegisterDate}"" type=""constant""/>
            <parameter key=""toRegisterDate"" value=""{inputRequestModel.ToRegisterDate}"" type=""constant""/>
            <parameter key=""fromExpireDate"" value=""{inputRequestModel.FromExpireDate}"" type=""constant""/>
            <parameter key=""toExpireDate"" value=""{inputRequestModel.ToExpireDate}"" type=""constant""/>
            <parameter key=""fromActiveDate"" value=""{inputRequestModel.FromActiveDate}"" type=""constant""/>
            <parameter key=""toActiveDate"" value=""{inputRequestModel.ToActiveDate}"" type=""constant""/>
            <parameter key=""customerType"" value=""{inputRequestModel.CustomerType.ToSafeInt()}"" type=""constant""/>
            <parameter key=""mandateType"" value=""{inputRequestModel.MandateType}"" type=""constant""/>
            <parameter key=""state"" value=""{inputRequestModel.State}"" type=""constant""/>
            <parameter key=""firstIndex"" value=""{inputRequestModel.FirstIndex}"" type=""constant""/>
            <parameter key=""maxResult"" value=""{inputRequestModel.MaxResult}"" type=""constant""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}

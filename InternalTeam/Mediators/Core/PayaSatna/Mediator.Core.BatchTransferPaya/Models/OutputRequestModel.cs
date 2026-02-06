using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Core.BatchTransferPaya.Models
{
    public static class OutputRequestModel
    {
        public static async Task GenerateRequestModel(DispatcherMessage dispatcherMessage, InputRequestModel requestItem, string requestTransactionId)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            dispatcherMessage.X_Www_Form_Urlencoded_Content =
$@"<list version=""2"">
 <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
 <usecase name=""register-group-ct-request-from-outer-service"" transactionId=""{requestTransactionId}"">
 <parameter key=""fileContent"" value=""{requestItem.FileContent}"" type=""constant""/>
 <parameter key=""fileUniqueIdentifier"" value=""{requestItem.FileUniqueIdentifier}"" type=""constant""/>
 <parameter key=""commissionDepositNumber"" value=""{requestItem.CommissionDepositNumber}"" type=""constant""/>
 <parameter key=""transferMoneyBillNumber"" value=""{requestItem.TransferMoneyBillNumber}"" type=""constant""/>
 <parameter key=""detailType"" value=""{requestItem.DetailType}"" type=""constant""/>
 <parameter key=""isRegisterDuplicateFileEnable"" value=""{requestItem.IsRegisterDuplicateFileEnable}"" type=""constant""/>
 <parameter key=""asyncTrackerId"" value=""{requestItem.AsyncTrackerId}"" type=""constant""/>
 </usecase>
 </usecases>
</list>";
        }
    }
}

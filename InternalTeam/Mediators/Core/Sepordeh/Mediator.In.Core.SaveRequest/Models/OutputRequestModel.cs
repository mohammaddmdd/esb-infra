using Mediator.In.Core.SaveRequest.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Text.Json.Nodes;

namespace Mediator.In.Core.SaveRequest.Models
{
    public class OutputRequestModel
    {
        public static async Task<string> CreateAsync(DispatcherMessage dispatcherMessage, string serviceCode)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            var inputRequestModel = new InputRequestModel();

            switch (serviceCode)
            {
                //SATNA
                case "register-C2C-message":
                    var registerC2CMessageInputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RegisterC2CMessageInputRequestModel>();
                    CommonHelper.AddSatnaTranaction(dispatcherMessage, registerC2CMessageInputRequestModel, currentBranch);
                    inputRequestModel = registerC2CMessageInputRequestModel;
                    break;

                //PAYA
                case "register-ct-request":
                    var registerCTRequestInputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RegisterCTRequestInputRequestModel>();
                    CommonHelper.AddPayaTranaction(dispatcherMessage, registerCTRequestInputRequestModel, currentBranch);
                    inputRequestModel = registerCTRequestInputRequestModel;
                    break;

                //ISSUE
                case "transfer-money-new":
                    var transferMoneyNewRequestInputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<TransferMoneyNewRequestInputRequestModel>();
                    CommonHelper.AddIssueTransaction(dispatcherMessage, transferMoneyNewRequestInputRequestModel, currentBranch);
                    inputRequestModel = transferMoneyNewRequestInputRequestModel;
                    break;

                default:
                    throw new MediatorException("Invalid ServiceCode", 1038);
            }

            var getTransactionModel = await dispatcherMessage.GetTransactionIdVer02(inputRequestModel.TransactionId);
            if (!getTransactionModel.IsSuccess)
            {
                throw new MediatorException("Check input TransactionId or BTS", getTransactionModel.RsCode);
            }

            var inputRequestJsonString = inputRequestModel.ToSafeJson();
            var jsonObject = JsonNode.Parse(inputRequestJsonString) as JsonObject;
            jsonObject.Remove("TransactionId");
            jsonObject.Remove("RequesterBranchCode");
            var requestBody = jsonObject.ToJsonString().Replace("\"", "\'");

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""save-request"" transactionId=""{getTransactionModel.RequestTransactionId}"">
            <parameter key=""serviceCode"" value=""{serviceCode}"" type=""constant""/>
            <parameter key=""requestBody"" value=""{requestBody}"" type=""constant""/>
            <parameter key=""requesterBranchCode"" value=""{inputRequestModel.RequesterBranchCode}"" type=""constant""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}

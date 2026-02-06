using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Core.GetReceiveOrReverseCommission.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            var returnOnlyCommissionAmount = inputRequestModel.ReturnOnlyCommissionAmount.HasValue ?
                inputRequestModel.ReturnOnlyCommissionAmount.ToString().ToLower() :
                "false";

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <list>
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/initialization"">
                                <usecase name=""get-receive-or-reverse-commission-service"" subsystem=""gl"" pattern=""pattern/get-receive-or-reverse-commission-service.txt"" transactionId=""{inputRequestModel.TransactionId}"">
                                <request no=""1"">
                                    <parameter key=""branchCode"" value=""{inputRequestModel.BranchCode}"" type=""constant""/>
                                    <parameter key=""isoCode"" value=""{inputRequestModel.IsoCode}"" type=""constant""/>
                                    <parameter key=""documentComment"" value=""{inputRequestModel.DocumentComment}"" type=""constant""/>
                                    <parameter key=""otherDocumentitem"" value=""{string.Join(",", inputRequestModel.DocumentItemType, inputRequestModel.DocumentItemValue)}"" type=""constant""/>
                                    <parameter key=""commissionCode"" value=""{inputRequestModel.CommissionCode}"" type=""constant""/>
                                    <parameter key=""item"" value=""{(inputRequestModel.Item != null && !inputRequestModel.Item.Any(x => string.IsNullOrEmpty(x.Name) || string.IsNullOrEmpty(x.Param)) ? MakeItemsString(inputRequestModel.Item) : "")}"" type=""constant""/>
                                    <parameter key=""receiveOrReverse"" value=""{inputRequestModel.ReceiveOrReverse.ToLower()}"" type=""constant""/>
                                    <parameter key=""returnOnlyCommissionAmount"" value=""{returnOnlyCommissionAmount}"" type=""constant""/>
                                </request>
                            </usecase>
                        </usecases>
                    </list>";
        }

        private static string MakeItemsString(List<Item> Items)
        {
            var builder = new StringBuilder();
            foreach (var item in Items)
            {
                builder.Append(item.Param + ",").Append(item.Name + "#");
            }
            return builder.ToString().TrimEnd('#');
        }
    }
}
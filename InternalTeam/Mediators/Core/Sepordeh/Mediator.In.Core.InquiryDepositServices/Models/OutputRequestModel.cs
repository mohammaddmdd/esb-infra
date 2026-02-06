using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Text;

namespace Mediator.In.Core.InquiryDepositServices.Models
{
    public class OutputRequest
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
                                    <usecase name=""inquiry-deposit-services"">
                                        <parameter key=""serviceName"" value=""{inputRequestModel.ServiceName}"" type=""constant""/>
                                        {AddOptionalTags(inputRequestModel)}
                                    </usecase>
                                </usecases>
                            </list>";
        }

        public static string AddOptionalTags(InputRequestModel inputRequestModel)
        {
            var sb = new StringBuilder();
            if (!string.IsNullOrEmpty(inputRequestModel.TransactionCode))
                sb.Append($@"<parameter key=""transactionCode"" value=""{inputRequestModel.TransactionCode}"" type=""constant""/>");

            if (!string.IsNullOrEmpty(inputRequestModel.TransactionId))
                sb.Append($@"<parameter key=""transactionId"" value=""{inputRequestModel.TransactionId}"" type=""constant""/>");

            if(!string.IsNullOrEmpty(inputRequestModel.TransferMoneyBill))
                sb.Append($@"<parameter key=""transferMoneyBill"" value=""{inputRequestModel.TransferMoneyBill}"" type=""constant""/>");

            if (!string.IsNullOrEmpty(inputRequestModel.TransferMoneyBillDate))
                sb.Append($@"<parameter key=""transferMoneyBillDate"" value=""{inputRequestModel.TransferMoneyBillDate}"" type=""constant""/>");

            if (!string.IsNullOrEmpty(inputRequestModel.AsyncTrackerId))
                sb.Append($@"<parameter key=""asyncTrackerId"" value=""{inputRequestModel.AsyncTrackerId}"" type=""constant""/>");

            return sb.ToString();
        }
    }
}

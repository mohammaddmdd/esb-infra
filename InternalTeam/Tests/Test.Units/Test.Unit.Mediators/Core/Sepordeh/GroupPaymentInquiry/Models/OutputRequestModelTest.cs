using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Test.Unit.Mediators.Core.Sepordeh.GroupPaymentInquiry.Models
{
    public class OutputRequestModelTest
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModelTest inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            var bankName = dispatcherMessage.ApiOptions["BankName"];

            if (bankName.ToLower() == "sepah" && string.IsNullOrWhiteSpace(inputRequestModel.RefundDeposit))
            {
                inputRequestModel.RefundDeposit = inputRequestModel.SourceDeposit;
            }

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""group-payment-inquiry"">
            <parameter key=""fileName"" value=""{inputRequestModel.FileName}"" type=""constant""/>
            <parameter key=""customerNo"" value=""{inputRequestModel.CustomerNumber}"" type=""constant""/>
            <parameter key=""sourceDeposit"" value=""{inputRequestModel.SourceDeposit}"" type=""constant""/>
            <parameter key=""refundDeposit"" value=""{inputRequestModel.RefundDeposit}"" type=""constant""/>
            <parameter key=""discountPercent"" value=""{inputRequestModel.DiscountPercent}"" type=""constant""/>
            <parameter key=""sourceDepositCommission"" value=""{inputRequestModel.SourceDepositCommission}"" type=""constant""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}

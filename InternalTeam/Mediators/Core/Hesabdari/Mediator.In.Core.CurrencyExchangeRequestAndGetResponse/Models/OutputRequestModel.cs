using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.CurrencyExchangeRequestAndGetResponse.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel, string requestTransactionId)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""currency-exchange-from-outer-service"" transactionId=""{requestTransactionId}"">
            <parameter key=""exchangeType"" value=""{inputRequestModel.ExchangeType}"" type=""constant""/>
            <parameter key=""receivedCurrency"" value=""{inputRequestModel.ReceivedCurrency}"" type=""constant""/>
            <parameter key=""paymentCurrency"" value=""{inputRequestModel.PaymentCurrency}"" type=""constant""/>
            <parameter key=""receivedExchangeRate"" value=""{inputRequestModel.ReceivedExchangeRate}"" type=""constant""/>
            <parameter key=""paymentExchangeRate"" value=""{inputRequestModel.PaymentExchangeRate}"" type=""constant""/>
            <parameter key=""receivedCurrencyAmount"" value=""{inputRequestModel.ReceivedCurrencyAmount}"" type=""constant""/>
            <parameter key=""paymentCurrencyAmount"" value=""{inputRequestModel.PaymentCurrencyAmount}"" type=""constant""/>
            <parameter key=""sourceReceivedType"" value=""{inputRequestModel.SourceReceivedType}"" type=""constant""/>
            <parameter key=""sourcePaymentType"" value=""{inputRequestModel.SourcePaymentType}"" type=""constant""/>
            <parameter key=""sourceReceivedNumber"" value=""{inputRequestModel.SourceReceivedNumber}"" type=""constant""/>
            <parameter key=""sourcePaymentNumber"" value=""{inputRequestModel.SourcePaymentNumber}"" type=""constant""/>
            <parameter key=""branchCode"" value=""{inputRequestModel.BranchCode}"" type=""constant""/>
            <parameter key=""comment"" value=""{inputRequestModel.Comment}"" type=""constant""/>
            <parameter key=""receivedBillSerialNumber"" value=""{inputRequestModel.ReceivedBillSerialNumber}"" type=""constant""/>
            <parameter key=""paymentBillSerialNumber"" value=""{inputRequestModel.PaymentBillSerialNumber}"" type=""constant""/>
            <parameter key=""receivedItemSOC"" value=""{inputRequestModel.ReceivedItemSOC}"" type=""constant""/>
            <parameter key=""paymentItemSOC"" value=""{inputRequestModel.PaymentItemSOC}"" type=""constant""/>
            <parameter key=""exchangeReason"" value=""{inputRequestModel.ExchangeReason}"" type=""constant""/>
            <parameter key=""receivedCurrencyBank"" value=""{inputRequestModel.ReceivedCurrencyBank}"" type=""constant""/>
            <parameter key=""paymentCurrencyBank"" value=""{inputRequestModel.PaymentCurrencyBank}"" type=""constant""/>
            <parameter key=""receivedAdvisingBank"" value=""{inputRequestModel.ReceivedAdvisingBank}"" type=""constant""/>
            <parameter key=""paymentAdvisingBank"" value=""{inputRequestModel.PaymentAdvisingBank}"" type=""constant""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}
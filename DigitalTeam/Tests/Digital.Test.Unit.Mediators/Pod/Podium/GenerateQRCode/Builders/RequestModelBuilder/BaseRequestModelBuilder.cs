using Digital.Test.Unit.Mediators.Pod.Podium.GenerateQRCode.Models;
using Digital.Test.Unit.Shared.Models;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GenerateQRCode.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder : GeneralInputRequestModel<InputRequestTest>
    {
        public static string SuccessStringRequestModel { get; }

        public static InputRequestTest SuccessRequestModel { get; }

        static BaseRequestModelBuilder()
        {
            SuccessStringRequestModel = BuildSuccessStringModel();
            SuccessRequestModel = BuildSuccessInputRequest();
        }

        private static InputRequestTest BuildValidModel()
        {
            return BuildSuccessInputRequest();
        }

        private static string BuildSuccessStringModel()
        {
            return @"{ ""InvoiceId"": ""1000"", ""ExtraContent"":false, ""Condition"": [ { ""ActionStatement"": [ {  ""Action"": ""11000001"", ""Type"": ""agvvbvbvbb"", ""Name"": ""action_a"" }, ""And"", { ""Action"": ""222"", ""Type"": ""bbb"", ""Name"": ""action_b"" } ] } ]}";
        }
    }
}
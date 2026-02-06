using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.Pod.PodTransfer.Models;

namespace Test.Unit.Mediators.Pod.PodTransfer.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequest ValidModel { get; }
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                        {
                            InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                        };

                return theoryData;
            }   
        }
        
        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                SrcUserId = "128128",
                Amount = "100",
                ToolCode = "TRANSFER_TOOL_USERID",
                ToolId = "2920",
                TransactionId = RandomGenerator.GenerateTransactionIdFourParts(string.Empty),
                Description = ""
            };
        }
    }
}

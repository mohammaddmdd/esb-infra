using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.Pod.TransferList.Models;
using Mediator.Ex.Pod.TransferList.Interfaces;

namespace Test.Unit.Mediators.Pod.TransferList.Builders.RequestModelBuilders.Properties
{
    public abstract class BaseRequestModelBuilder
    {
        public static IInputRequest ValidModel { get; }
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
        private static InPure BuildValidModel()
        {
            return new InPure()
            {
                SrcUserId = "",
                Wallet= "PODLAND_WALLET",
                ToolCode= "",
                ToolId= "",
                Type= "",
                TransactionId = "C5163-dfdf5ef83c3f407eb4aefb07ed6ac702-20211213115817725-3669",
                FromDate="",
                ToDate=""          
            };
        }
    }
}

using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.PodDgt.VirtualBillReceipt.Models;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.VirtualBillReceipt.Builders.RequestModelBuilders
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
                BillId = RandomGenerator.StringMaker.Get(),
                PayDate = RandomGenerator.StringMaker.Get(),
                PayId = RandomGenerator.StringMaker.Get(),
                RefId = RandomGenerator.StringMaker.Get(),
                SendDate = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}

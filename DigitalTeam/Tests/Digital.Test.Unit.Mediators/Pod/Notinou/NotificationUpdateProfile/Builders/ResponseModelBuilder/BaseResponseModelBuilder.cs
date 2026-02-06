using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.NotificationUpdateProfile.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildSuccessModel();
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
        private static Response BuildSuccessModel()
        {
            return new Response()
            {
                Content = "پروفایل با موفقیت به روزرسانی شد.",
                ErrorCode = RandomGenerator.StringMaker.Get(0),
                HasError = false,
                TotalCount = RandomGenerator.LongMaker.Get(),
                Price = RandomGenerator.DoubleMaker.Get(),

            };
        }
    }
}
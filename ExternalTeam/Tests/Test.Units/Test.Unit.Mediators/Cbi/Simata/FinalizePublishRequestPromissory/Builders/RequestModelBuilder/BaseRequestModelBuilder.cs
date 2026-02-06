using Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Simata.FinalizePublishRequestPromissory.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        #region PrivateFileds

        private static string _successModel = $@"{{
                                                    ""RequestId"": ""{RandomGenerator.StringMaker.Get()}"",
                                                    ""SignedPdf"": ""{RandomGenerator.StringMaker.Get()}"",
                                                    ""PaymentId"": ""{RandomGenerator.LongMaker.Get()}"",
                                                    ""ClientInfo"": ""{RandomGenerator.StringMaker.Get()}""
                                                }}";      
        #endregion

        public static InputRequest ValidModel { get; }
        public static string StringValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
            StringValidModel = _successModel;
        }
        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> StringSuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, _successModel)
                };

                return theoryData;
            }
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                RequestId = RandomGenerator.StringMaker.Get(),
                SignedPdf = RandomGenerator.StringMaker.Get(),
                PaymentId = RandomGenerator.LongMaker.Get(),
                ClientInfo = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}

using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.SamaCheque.GetBouncedChequeByIdCheque.Models;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetBouncedChequeByIdCheque.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        #region PrivateFileds

        private static string _successfulModel = @"{""IdCheque"":""100000200"", ""RequestInfo"":""9151711128""}";

        #endregion

        public static InputRequest ValidModel { get; }
        public static string StringValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
            StringValidModel = _successfulModel;
        }
        public static TheoryData<InputTest> SuccessfulModel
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

        public static TheoryData<InputTest> StringSuccessfulModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, _successfulModel)
                };

                return theoryData;
            }
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                IdCheque = RandomGenerator.LongMaker.Get(),
                RequestInfo = RandomGenerator.StringMaker.Get()
            };
        }
    }
}

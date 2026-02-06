using Mediator.Ex.Safteh.PublishRequestPromissory.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Simata.PublishRequestPromissory.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        #region PrivateFileds

        private static string _successModel = $@"{{""IssuerType"": ""{RandomGenerator.StringMaker.Get()}"",""IssuerNN"": ""{RandomGenerator.StringMaker.GetNumeric(10)}"",""IssuerSanaCode"": ""{RandomGenerator.StringMaker.GetNumeric(10)}"",""IssuerCellphone"": {RandomGenerator.LongMaker.Get()},""IssuerFullName"": ""{RandomGenerator.StringMaker.Get()}"",""IssuerAccountNumber"": ""{RandomGenerator.StringMaker.GetNumeric(10)}"",""IssuerAddress"": ""{RandomGenerator.StringMaker.Get()}"",""IssuerPostalCode"": ""{RandomGenerator.StringMaker.GetNumeric(10)}"",""RecipientType"": ""{RandomGenerator.StringMaker.Get()}"",""RecipientNN"": ""{RandomGenerator.StringMaker.GetNumeric(10)}"",""RecipientSanaCode"": ""{RandomGenerator.StringMaker.GetNumeric(10)}"",""RecipientCellphone"": {RandomGenerator.LongMaker.Get()},""RecipientFullName"": ""{RandomGenerator.StringMaker.Get()}"",""RecipientAddress"": ""{RandomGenerator.StringMaker.Get()}"",""Amount"": {RandomGenerator.LongMaker.Get()},""DueDate"": ""{RandomGenerator.StringMaker.GetDateTimeNow("yyyyMMdd")}"",""Description"": ""{RandomGenerator.StringMaker.Get()}"",""ClientInfo"": ""{RandomGenerator.StringMaker.Get()}""}}";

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
                IssuerType = RandomGenerator.StringMaker.Get(),
                IssuerNN = RandomGenerator.StringMaker.GetNumeric(10),
                IssuerSanaCode = RandomGenerator.StringMaker.GetNumeric(10),
                IssuerCellphone = RandomGenerator.LongMaker.Get(),
                IssuerFullName = RandomGenerator.StringMaker.Get(),
                IssuerAccountNumber = RandomGenerator.StringMaker.GetNumeric(10),
                IssuerAddress = RandomGenerator.StringMaker.Get(),
                IssuerPostalCode = RandomGenerator.StringMaker.GetNumeric(10),
                RecipientType = RandomGenerator.StringMaker.Get(),
                RecipientNN = RandomGenerator.StringMaker.GetNumeric(10),
                RecipientSanaCode = RandomGenerator.StringMaker.GetNumeric(10),
                RecipientCellphone = RandomGenerator.LongMaker.Get(),
                RecipientFullName = RandomGenerator.StringMaker.Get(),
                RecipientAddress = RandomGenerator.StringMaker.Get(),
                Amount = RandomGenerator.LongMaker.Get(),
                DueDate = RandomGenerator.StringMaker.GetDateTimeNow("yyyyMMdd"),
                Description = RandomGenerator.StringMaker.Get(),
                ClientInfo = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}

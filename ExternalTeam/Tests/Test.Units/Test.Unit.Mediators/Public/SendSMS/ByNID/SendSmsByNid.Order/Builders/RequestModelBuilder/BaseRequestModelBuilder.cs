using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Public.SendSMS.ByNID.SendSmsByNid.Order.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Public.SendSMS.ByNID.SendSmsByNid.Order.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessfullyTheory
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

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest
            {
                NationalId = new List<string> { RandomGenerator.StringMaker.GetNumeric(11), RandomGenerator.StringMaker.GetNumeric(11) },
                Message = RandomGenerator.StringMaker.Get(),
                SmsType = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}
